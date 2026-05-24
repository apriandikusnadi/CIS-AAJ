namespace CIS.DTO
{
    public class ProductDto
    {
        public Guid PrdId { get; set; }
        public string? PrdName { get; set; }
        public string? PrdCode { get; set; }
        public string? ParamName { get; set; }
        public string? UnitName { get; set; }
        public string? MethodName { get; set; }
        public string? SpecName { get; set; }


        public string? Note { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

    }
}
