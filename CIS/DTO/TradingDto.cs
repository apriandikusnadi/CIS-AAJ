namespace CIS.DTO
{
    public class TradingDto
    {
        public Guid TraderId { get; set; }
        public string TraderName { get; set; }
        public string? Location { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

    }
}
