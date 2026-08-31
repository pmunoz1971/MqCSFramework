using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MqCSFramework;
using MqCSFramework.Sender;
using MqCSFramework.Consumer;

namespace MqCSFramework.Tests;

public class DiRegistrationTests
{
    [Fact]
    public void AddMqSender_RegistersKeyedStandardSender()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddMqSender("test", opts =>
        {
            opts.Connection.HostName = "localhost";
            opts.RoutingKey = "test-queue";
        });

        var provider = services.BuildServiceProvider();
        var sender = provider.GetKeyedService<IStandardSender>("test");

        Assert.NotNull(sender);
    }

    [Fact]
    public void AddMqRpcSender_RegistersKeyedRpcSender()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddMqRpcSender("test-rpc", opts =>
        {
            opts.Connection.HostName = "localhost";
            opts.RoutingKey = "rpc-queue";
        });

        var provider = services.BuildServiceProvider();
        var sender = provider.GetKeyedService<IRpcSender>("test-rpc");

        Assert.NotNull(sender);
    }

    [Fact]
    public void AddMqConsumer_RegistersConsumerRegistration()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddMqConsumer("test-consumer", opts =>
        {
            opts.Connection.HostName = "localhost";
            opts.QueueName = "test-queue";
        });

        var provider = services.BuildServiceProvider();
        var registrations = provider.GetServices<Consumer.Internal.ConsumerRegistration>();

        Assert.Single(registrations);
    }

    [Fact]
    public void AddMqCSFramework_FromConfiguration_RegistersSendersAndConsumers()
    {
        var inMemoryConfig = new Dictionary<string, string?>
        {
            ["MqCSFramework:Senders:orders:Connection:HostName"] = "localhost",
            ["MqCSFramework:Senders:orders:RoutingKey"] = "orders-queue",
            ["MqCSFramework:Consumers:orders:Connection:HostName"] = "localhost",
            ["MqCSFramework:Consumers:orders:QueueName"] = "orders-queue"
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemoryConfig)
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddMqCSFramework(configuration);

        var provider = services.BuildServiceProvider();

        var sender = provider.GetKeyedService<IStandardSender>("orders");
        var consumerRegs = provider.GetServices<Consumer.Internal.ConsumerRegistration>();

        Assert.NotNull(sender);
        Assert.Single(consumerRegs);
    }

    [Fact]
    public void Architecture_ContractsAssembly_DoesNotDependOnSenderOrConsumer()
    {
        var contractsAssembly = typeof(IMessageProcessor).Assembly;
        var referencedAssemblies = contractsAssembly.GetReferencedAssemblies().Select(a => a.Name).ToList();

        // Contracts must stay pure and not reference transport implementations
        Assert.DoesNotContain("MqCSFramework.Sender", referencedAssemblies);
        Assert.DoesNotContain("MqCSFramework.Consumer", referencedAssemblies);
    }
}
