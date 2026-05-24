using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class Department
{
    public Guid Id { get; set; }

    public string? DeptName { get; set; }

    /// <summary>
    /// Soft Delete
    /// </summary>
    public bool? IsDelete { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
