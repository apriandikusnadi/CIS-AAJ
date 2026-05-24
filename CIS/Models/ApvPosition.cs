using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class ApvPosition
{
    public Guid Id { get; set; }

    /// <summary>
    /// Position Name: Originator, HOD, dll
    /// </summary>
    public string? PosName { get; set; }

    /// <summary>
    /// Keterangan
    /// </summary>
    public string? Note { get; set; }

    /// <summary>
    /// Singkatan penamaan saja
    /// </summary>
    public string? Flag { get; set; }

    public virtual ICollection<FlowHeader> FlowHeaders { get; set; } = new List<FlowHeader>();
}
