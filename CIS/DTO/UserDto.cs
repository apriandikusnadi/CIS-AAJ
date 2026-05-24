namespace CIS.DTO
{
    public class UserDto
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string DisplayName { get; set; }
        public string? UserMail { get; set; }
        public string? Pwd { get; set; }
        public Guid? IdRoleHd { get; set; }
        public Guid? DeptId { get; set; }
        // friendly names for UI display (optional)
        public string? DeptName { get; set; }
        public string? RoleName { get; set; }
        public bool IsStatus { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

    }
}
