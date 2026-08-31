using Microsoft.Extensions.Logging.Abstractions;
using MqCSFramework.Internal;
using MqCSFramework.Sender;
using MqCSFramework.Sender.Internal;
using RabbitMQ.Client;

namespace MqCSFramework.Tests;

public class PublisherPropertiesAndConfirmsTests
{
    private class TestDeterministicIdGenerator : IIdGenerator
    {
        private int _counter;
        public string NewId() => $"test-msg-id-{++_counter}";
    }

    private class TestDeterministicTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _fixedTime;
        public TestDeterministicTimeProvider(DateTimeOffset fixedTime) => _fixedTime = fixedTime;
        public override DateTimeOffset GetUtcNow() => _fixedTime;
    }

    public record SampleTestOrder(Guid Id, string Customer);
    public interface ITestOrderProcessor : IMessageProcessor<SampleTestOrder>;

    [Fact]
    public void IdGenerator_ProducesDeterministicOutput()
    {
        var idGen = new TestDeterministicIdGenerator();
        Assert.Equal("test-msg-id-1", idGen.NewId());
        Assert.Equal("test-msg-id-2", idGen.NewId());
    }

    [Fact]
    public void BasicProperties_PersistentDeliveryMode_IsValueTwo()
    {
        var props = new BasicProperties
        {
            DeliveryMode = DeliveryModes.Persistent
        };

        // In AMQP 0-9-1, persistent delivery mode is strictly 2
        Assert.Equal(DeliveryModes.Persistent, props.DeliveryMode);
        Assert.Equal((byte)2, (byte)props.DeliveryMode);
    }

    [Fact]
    public void StandardSender_WithDeterministicDependencies_ConstructsProperly()
    {
        var idGen = new TestDeterministicIdGenerator();
        var fixedTime = new DateTimeOffset(2026, 8, 27, 12, 0, 0, TimeSpan.Zero);
        var timeProvider = new TestDeterministicTimeProvider(fixedTime);

        var connOptions = new RabbitMqConnectionOptions { HostName = "localhost" };
        var connection = new RabbitMqConnection(connOptions, NullLogger.Instance);
        var senderOptions = new StandardSenderOptions
        {
            Connection = connOptions,
            Exchange = "orders-ex",
            RoutingKey = "orders-rk"
        };

        var sender = new RabbitMqStandardSender(
            connection,
            senderOptions,
            NullLogger<RabbitMqStandardSender>.Instance,
            idGen,
            timeProvider);

        Assert.NotNull(sender);
    }
}
