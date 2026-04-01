namespace BackendChallenge.Api.Domain.Services
{
    public sealed class DataLoadState
    {
        public bool IsLoaded { get; private set; }
        public bool HasError { get; private set; }
        public string? ErrorMessage { get; private set; }

        public void MarkAsLoaded()
        {
            IsLoaded = true;
            HasError = false;
            ErrorMessage = null;
        }

        public void MarkAsFailed(string? errorMessage)
        {
            IsLoaded = false;
            HasError = true;
            ErrorMessage = errorMessage;
        }
    }
}
