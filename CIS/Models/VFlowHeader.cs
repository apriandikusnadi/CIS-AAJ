using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class VFlowHeader
{
    public Guid Id { get; set; }

    public Guid? FlowNameId { get; set; }

    public string? FlowName { get; set; }

    public Guid? ApvPositionId { get; set; }

    public string? PosName { get; set; }

    public int? Urutan { get; set; }
}
