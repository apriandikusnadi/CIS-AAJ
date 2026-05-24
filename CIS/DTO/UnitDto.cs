namespace CIS.DTO
{
    public class UnitDto
    {
        public Guid UnitId { get; set; }
        public string UnitName { get; set; }
        public string? Note { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

    }
}
