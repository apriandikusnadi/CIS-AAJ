namespace CIS.DTO
{
    public class SpecDto
    {
        public Guid SpecId { get; set; }
        public string SpecName { get; set; }
        public string? Note { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

    }
}
