using System.Net;
using System.Text.Json;
using VideoPlayer.E2E.Tests.Support;

namespace VideoPlayer.E2E.Tests.Tests;

/// <summary>Headless-Negativkontrollen des App-Abschlusszauns; startet keine App.</summary>
public sealed class DevApiClientTests_SourceCompletion
{
    /// <summary>Vorliegende aktuelle Daten und fremde Abschlüsse ersetzen den korrelierten Abschluss nicht.</summary>
    /// <param name="complete">Der erwartete Abschluss erscheint später; sonst wird abgebrochen.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task WaitForSourceResponse_MissingOrDelayedCompletion_DoesNotAcceptExistingState(bool complete)
    {
        var oldId = Guid.NewGuid();
        var unrelatedId = Guid.NewGuid();
        var secondRead = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var cancel = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        var reads = 0;
        using var handler = new ModelHandler(async ct =>
        {
            if (Interlocked.Increment(ref reads) == 1)
                return new DevApiModel { SourceResponseCompletedRequestIds = [unrelatedId], SourceBrowserItemTitles = ["Neu"] };
            secondRead.TrySetResult();
            await release.Task.WaitAsync(ct);
            return new DevApiModel { SourceResponseCompletedRequestIds = [unrelatedId, oldId], SourceBrowserItemTitles = ["Neu"] };
        });
        using var client = new DevApiClient(1, new HttpClient(handler));
        try
        {
            var waiting = client.WaitForSourceResponseAsync(oldId, cancel.Token);
            await secondRead.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
            Assert.False(waiting.IsCompleted);
            if (complete)
            {
                release.TrySetResult();
                Assert.Contains(oldId, (await waiting).SourceResponseCompletedRequestIds);
            }
            else
            {
                cancel.Cancel();
                await Assert.ThrowsAnyAsync<OperationCanceledException>(() => waiting);
            }
        }
        finally { release.TrySetResult(); }
    }

    /// <summary>Nach korreliertem Abschluss wird ein tatsächlich übernommener Altinhalt sichtbar beanstandet.</summary>
    [Fact]
    public async Task WaitForSourceResponse_AppliedOldResults_FailsCurrentResultsAssertion()
    {
        var oldId = Guid.NewGuid();
        using var handler = new ModelHandler(_ => Task.FromResult(new DevApiModel
        {
            SourceResponseCompletedRequestIds = [oldId],
            SourceBrowserItemTitles = ["Alt Sitzung 01"]
        }));
        using var client = new DevApiClient(1, new HttpClient(handler));

        var result = await client.WaitForSourceResponseAsync(oldId, TestContext.Current.CancellationToken);

        Assert.NotNull(Record.Exception(() => Assert.Equal(["Neu Sitzung 01"], result.SourceBrowserItemTitles)));
    }

    private sealed class ModelHandler(Func<CancellationToken, Task<DevApiModel>> read) : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Assert.Equal("/model", request.RequestUri?.AbsolutePath);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonSerializer.Serialize(await read(cancellationToken)))
            };
        }
    }
}
