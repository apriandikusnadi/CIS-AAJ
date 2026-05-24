using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class MasterUnit
{
    public Guid Id { get; set; }

    public string? Unit { get; set; }

    public string? Note { get; set; }

    public bool? IsDelete { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<ProductParameter> ProductParameters { get; set; } = new List<ProductParameter>();
}
