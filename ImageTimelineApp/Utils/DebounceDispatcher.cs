namespace ImageTimelineApp.Utils
{
    public sealed class DebounceDispatcher
    {
        private readonly int _delayMs;
        private CancellationTokenSource? _cts;

        public DebounceDispatcher(int delayMs) => _delayMs = delayMs;

        public void Invoke(Action action)
        {
            _cts?.Cancel();
            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            Task.Delay(_delayMs, token).ContinueWith(t =>
            {
                if (!t.IsCanceled) action();
            }, TaskScheduler.FromCurrentSynchronizationContext());
        }
    }
}
