using Shyryi.UI.MVVM.Base.Threading;

namespace Shyryi.UI.MVVM.Tests.Fakes;

// Simulates a background thread: posted actions wait until the test drains the queue.
public sealed class FakeUiDispatcher :
    IUiDispatcher
{
    private readonly Queue<Action> _posted = new();

    public bool HasAccess { get; set; }

    public int PostedCount => _posted.Count;

    public bool CheckAccess() => HasAccess;

    public void Post(Action action) => _posted.Enqueue(action);

    public void RunPosted()
    {
        while (_posted.TryDequeue(out var action))
        {
            action();
        }
    }
}
