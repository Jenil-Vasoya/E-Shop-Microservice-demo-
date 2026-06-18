namespace NexusBridge.Shared.Exceptions
{
    public class ApiErrorResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = default!;
    }
}
