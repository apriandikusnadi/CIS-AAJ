using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class FlowName
{
    public Guid Id { get; set; }

    /// <summary>
    /// Flow Name: SO, COA
    /// </summary>
    public string? FlowName1 { get; set; }

    public string? Note { get; set; }

    public virtual ICollection<FlowHeader> FlowHeaders { get; set; } = new List<FlowHeader>();
}
