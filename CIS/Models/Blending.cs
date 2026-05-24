using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class Blending
{
    public Guid Id { get; set; }

    public Guid? FlowId { get; set; }

    public Guid? Sohid { get; set; }

    public bool? IsDelete { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
