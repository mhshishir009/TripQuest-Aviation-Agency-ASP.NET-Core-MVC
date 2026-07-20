namespace CoreIdentityWithOWIN.Models
{
    public class AirlineSummaryModel
    {
        public int AirlineId { get; set; }
        public string AirlineName { get; set; } = null!;
        public int Count { get; set; }
        public decimal TicketFareCollection { get; set; }
    }
}
