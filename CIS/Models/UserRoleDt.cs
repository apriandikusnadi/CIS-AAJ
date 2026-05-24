using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class UserRoleDt
{
    public Guid Id { get; set; }

    /// <summary>
    /// Id from table UserRoleHeader
    /// </summary>
    public Guid? HeaderId { get; set; }

    /// <summary>
    /// Id from Tabel Menu
    /// </summary>
    public Guid? MenuId { get; set; }

    public bool? IsOpen { get; set; }

    public bool? IsAdd { get; set; }

    public bool? IsEdit { get; set; }

    public bool? IsDelete { get; set; }

    /// <summary>
    /// Id User
    /// </summary>
    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    /// <summary>
    /// Id User
    /// </summary>
    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual UserRoleHd? Header { get; set; }

    public virtual MenuItem? Menu { get; set; }
}
