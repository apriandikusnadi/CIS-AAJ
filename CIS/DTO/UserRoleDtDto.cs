namespace CIS.DTO
{
    public class UserRoleDtDto
    {
        public Guid? IdRole { get; set; }
        public Guid? IdMenu { get; set; }
        public string? MainMenu { get; set; }
        public string? ItemMenu { get; set; }
        public bool? isOpen { get; set; }
        public bool? isAdd { get; set; }
        public bool? isEdit { get; set; }
        public bool? isDelete { get; set; }

        public int? SortNumber { get; set; }

    }
}
