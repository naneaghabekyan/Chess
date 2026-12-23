namespace Chess.Domain.Responses
{
    public class MatchHistoryResponse
    {
        public string MatchType { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Winner { get; set; }
    }
}
