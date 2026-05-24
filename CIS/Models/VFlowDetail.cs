using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class VFlowDetail
{
    public Guid FlowDtId { get; set; }

    public Guid? FlowHdId { get; set; }

    public Guid? UserId { get; set; }

    public string? UserName { get; set; }

    public string? PosName { get; set; }
}
