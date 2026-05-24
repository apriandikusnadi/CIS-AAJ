namespace CIS.DTO
{
    public class ProductParameterDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public Guid ParamId { get; set; }
        public Guid MethodId { get; set; }
        public Guid UnitId { get; set; }
        public Guid SpecId { get; set; }

        // Display Names (for UI)
        public string? ParamName { get; set; }
        public string? MethodName { get; set; }
        public string? UnitName { get; set; }
        public string? SpecName { get; set; }
    }
}
