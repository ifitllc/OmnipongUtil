namespace OmnipongUtil.Helpers
{
    public class NotifyProgress<TEventArgs> where TEventArgs : ProgressEventArgs
    {
        public event EventHandler<TEventArgs> ProgressUpdated;

        protected virtual void OnProgressUpdated(TEventArgs e)
        {
            EventHandler<TEventArgs> handler = ProgressUpdated;
            ProgressUpdated?.Invoke(this, e);
        }
    }
}
