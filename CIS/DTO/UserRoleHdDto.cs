namespace CIS.DTO
{
    public class UserRoleHdDto
    {
        public Guid? Id { get; set; }
        public string? RoleName { get; set; }

        public List<UserRoleDtDto> RoleDetail_Dto { get; set; }

    }
}
