namespace Chess.Domain.Responses
{
    public class GlobalExceptionResponse
    {
        public int StatusCode { get; set; }
        public string Title { get; set; }
        public string ExceptionMessage { get; set; }
    }
}
