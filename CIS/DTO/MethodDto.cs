namespace CIS.DTO
{
    public class MethodDto
    {
        public Guid MethodId { get; set; }
        public string MethodName { get; set; }
        public string? Note { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

    }
}
