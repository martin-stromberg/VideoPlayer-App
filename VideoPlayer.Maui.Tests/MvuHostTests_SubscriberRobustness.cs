using Microsoft.Extensions.Logging;
using VideoPlayer.Maui.Tests.Stubs;
using VideoPlayer.Mvu;

namespace VideoPlayer.Maui.Tests;

/// <summary>Tests für die Isolation fehlschlagender <see cref="MvuHost"/>-Subscriber.</summary>
public sealed class MvuHostTests_SubscriberRobustness
{
    private sealed class RecordingEffectHandler : IAppEffectHandler
    {
        public List<AppEffect> Effects { get; } = [];

        public Task HandleAsync(AppEffect effect, CancellationToken cancellationToken = default)
        {
            Effects.Add(effect);
            return Task.CompletedTask;
        }
    }

    /// <summary>Prüft DispatchAsync: eine ModelChanged-Ausnahme blockiert weder spätere Subscriber noch die Effektkette.</summary>
    [Fact]
    public async Task DispatchAsync_ModelChangedSubscriberThrows_RemainingSubscribersAndEffectsRun()
    {
        var handler = new RecordingEffectHandler();
        var logging = new RecordingLoggerProvider();
        var host = new MvuHost(handler, logger: logging.CreateLogger<MvuHost>());
        var laterSubscriberRuns = 0;
        host.ModelChanged += (_, _) => throw new InvalidOperationException("UI-Subscriberfehler");
        host.ModelChanged += (_, _) => laterSubscriberRuns++;

        await host.DispatchAsync(new StartupRequestedMessage(), TestContext.Current.CancellationToken);

        Assert.Equal(1, laterSubscriberRuns);
        Assert.NotEmpty(handler.Effects);
        var entry = Assert.Single(logging.Entries, e => e.Level == LogLevel.Error);
        Assert.Contains("ModelChanged-Subscriber", entry.Message, StringComparison.Ordinal);
    }

    /// <summary>Prüft DispatchAsync: eine PropertyChanged-Ausnahme blockiert weder ModelChanged noch die Effektkette.</summary>
    [Fact]
    public async Task DispatchAsync_PropertyChangedSubscriberThrows_ModelChangedAndEffectsRun()
    {
        var handler = new RecordingEffectHandler();
        var logging = new RecordingLoggerProvider();
        var host = new MvuHost(handler, logger: logging.CreateLogger<MvuHost>());
        var modelChangedRuns = 0;
        host.PropertyChanged += (_, _) => throw new InvalidOperationException("Binding-Subscriberfehler");
        host.ModelChanged += (_, _) => modelChangedRuns++;

        await host.DispatchAsync(new StartupRequestedMessage(), TestContext.Current.CancellationToken);

        Assert.Equal(1, modelChangedRuns);
        Assert.NotEmpty(handler.Effects);
        var entry = Assert.Single(logging.Entries, e => e.Level == LogLevel.Error);
        Assert.Contains("PropertyChanged-Subscriber", entry.Message, StringComparison.Ordinal);
    }
}
