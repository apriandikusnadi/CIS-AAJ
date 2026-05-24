using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class User
{
    public Guid Id { get; set; }

    public string? UserName { get; set; }

    public string? DisplayName { get; set; }

    public string? Pwd { get; set; }

    public string? Mail { get; set; }

    public Guid? IdRoleHd { get; set; }

    public Guid? DeptId { get; set; }

    public bool? IsDelete { get; set; }

    /// <summary>
    /// 0 = Local 1 = Domain
    /// </summary>
    public bool? IsStatus { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual Department? Dept { get; set; }

    public virtual ICollection<FlowDetail> FlowDetails { get; set; } = new List<FlowDetail>();

    public virtual UserRoleHd? IdRoleHdNavigation { get; set; }

    public virtual ICollection<UserTask> UserTaskSubmitteds { get; set; } = new List<UserTask>();

    public virtual ICollection<UserTask> UserTaskUsers { get; set; } = new List<UserTask>();
}
