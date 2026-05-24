using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class UserRoleHd
{
    public Guid Id { get; set; }

    public string? RoleName { get; set; }

    /// <summary>
    /// Description of role
    /// </summary>
    public string? Description { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<UserRoleDt> UserRoleDts { get; set; } = new List<UserRoleDt>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
