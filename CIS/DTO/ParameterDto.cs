namespace CIS.DTO
{
    public class ParameterDto
    {
        public Guid ParamId { get; set; }
        public string ParamName { get; set; }
        public string? Note { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

    }
}
