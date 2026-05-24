using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class ProductSpec
{
    public Guid Id { get; set; }

    public Guid? ProductId { get; set; }

    public Guid? SpecId { get; set; }

    public virtual Product? Product { get; set; }

    public virtual MasterSpec? Spec { get; set; }
}
