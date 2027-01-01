#if DEBUG || DEV_API
namespace VideoPlayer.Mvu.DevApi;

/// <summary>Begrenzter Diagnoseverlauf abgeschlossener Quellenantworten außerhalb des App-Modells.</summary>
public sealed class SourceResponseDiagnostics
{
    private readonly object gate = new();
    private readonly Queue<Guid> started = new();
    private readonly Queue<Guid> completed = new();

    private static readonly SourceResponseDiagnostics shared = new();

    /// <summary>Prozesslokaler Verlauf der Debug-App.</summary>
    public static SourceResponseDiagnostics Shared => shared;

    /// <summary>Kopiert höchstens die letzten 128 abgeschlossenen Abrufkennungen.</summary>
    /// <returns>Unabhängiger Snapshot in Abschlussreihenfolge.</returns>
    public IReadOnlyList<Guid> Snapshot()
    {
        lock (gate) return completed.ToArray();
    }

    /// <summary>Kopiert höchstens die letzten 128 gestarteten Abrufkennungen.</summary>
    /// <returns>Unabhängiger Snapshot in Startreihenfolge.</returns>
    public IReadOnlyList<Guid> SnapshotStarted()
    {
        lock (gate) return started.ToArray();
    }

    /// <summary>Vermerkt den tatsächlichen Beginn eines Quellenabruf-Effekts.</summary>
    /// <param name="requestId">Kennung des gestarteten Versuchs.</param>
    public void ObserveStarted(Guid requestId)
    {
        lock (gate)
        {
            started.Enqueue(requestId);
            while (started.Count > 128) started.Dequeue();
        }
    }

    /// <summary>Liest Start- und Abschlusskennungen vor dem Modell, damit ein Eintrag niemals mit einem älteren Modell kombiniert wird.</summary>
    /// <param name="readModel">Liest das aktuelle unveränderliche App-Modell nach den Diagnoselisten.</param>
    /// <returns>Debug-Snapshot mit konservativem Start-/Abschlussverlauf.</returns>
    public DevApiModelSnapshot Capture(Func<AppModel> readModel)
    {
        var startedIds = SnapshotStarted();
        var completions = Snapshot();
        return DevApiModelSnapshot.FromModel(readModel()) with
        {
            SourceResponseStartedRequestIds = startedIds,
            SourceResponseCompletedRequestIds = completions
        };
    }

    /// <summary>Vermerkt die Kennung erst nach erfolgreichem Abschluss der tatsächlichen Verarbeitung.</summary>
    /// <param name="requestId">Kennung aus der eingegangenen Quellenantwort.</param>
    /// <param name="process">Vollständig abzuwartende App-Verarbeitung.</param>
    /// <returns>Abschluss einschließlich Diagnoseeintrag; Fehler werden weitergereicht.</returns>
    public async Task ObserveAsync(Guid requestId, Func<Task> process)
    {
        await process();
        lock (gate)
        {
            completed.Enqueue(requestId);
            while (completed.Count > 128) completed.Dequeue();
        }
    }
}
#endif
