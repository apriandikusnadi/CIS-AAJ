using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class MenuItem
{
    public Guid Id { get; set; }

    public string? MainMenu { get; set; }

    public string? ItemMenu { get; set; }

    /// <summary>
    /// For Sorting of View Menu
    /// </summary>
    public int? Sorting { get; set; }

    public virtual ICollection<UserRoleDt> UserRoleDts { get; set; } = new List<UserRoleDt>();
}
