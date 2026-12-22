namespace Models
{
    public class MatchHistory
    {
        public string MatchType { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Winner { get; set; }
    }
}
