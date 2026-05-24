namespace CIS.DTO
{
    public class BuyerDto
    {
        public Guid BuyerId { get; set; }
        public string BuyerName { get; set; }
        public string? Location { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }


    }
}
