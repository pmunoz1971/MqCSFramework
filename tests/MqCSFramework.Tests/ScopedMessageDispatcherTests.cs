using Microsoft.Extensions.DependencyInjection;

namespace MqCSFramework.Tests;

public class ScopedMessageDispatcherTests
{
    public interface IScopedService : IDisposable
    {
        bool IsDisposed { get; }
        Guid InstanceId { get; }
    }

    public class ScopedService : IScopedService
    {
        public bool IsDisposed { get; private set; }
        public Guid InstanceId { get; } = Guid.NewGuid();

        public void Dispose()
        {
            IsDisposed = true;
        }
    }

    public record TestMessage(string Text);

    public interface IScopedProcessor : IMessageProcessor<TestMessage>
    {
        IScopedService ScopedService { get; }
    }

    public class ScopedProcessor : StandardProcessor<TestMessage>, IScopedProcessor
    {
        public IScopedService ScopedService { get; }

        public ScopedProcessor(IScopedService scopedService)
        {
            ScopedService = scopedService;
        }

        public override Task ProcessAsync(TestMessage message, MessageContext context, CancellationToken ct = default)
        {
            return Task.CompletedTask;
        }
    }

    [Fact]
    public void ScopedProcessor_ResolvesAndDisposesWithinServiceScope()
    {
        var services = new ServiceCollection();
        services.AddScoped<IScopedService, ScopedService>();
        services.AddScoped<IScopedProcessor, ScopedProcessor>();

        var rootProvider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true
        });

        IScopedService? capturedService = null;

        // Simulating the per-message scope creation implemented in MqConsumer
        using (var scope = rootProvider.CreateScope())
        {
            var processor = scope.ServiceProvider.GetRequiredService<IScopedProcessor>();
            Assert.NotNull(processor);
            Assert.NotNull(processor.ScopedService);
            Assert.False(processor.ScopedService.IsDisposed);

            capturedService = processor.ScopedService;
        }

        // Once the scope is disposed, the scoped dependency must be disposed
        Assert.NotNull(capturedService);
        Assert.True(capturedService.IsDisposed);
    }
}
