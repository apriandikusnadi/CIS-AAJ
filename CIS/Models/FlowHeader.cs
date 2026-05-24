using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class FlowHeader
{
    public Guid Id { get; set; }

    /// <summary>
    /// Type name nya: SO, COA.     SO = MKT_ORG - FC.        COA = LAB_ORG - LAB_HOD - MKT_ORG - MKT_HOD  dari tbl FlowName
    /// </summary>
    public Guid? FlowNameId { get; set; }

    /// <summary>
    /// from tabel ApvPosition
    /// </summary>
    public Guid? ApvPositionId { get; set; }

    public int? Urutan { get; set; }

    public virtual ApvPosition? ApvPosition { get; set; }

    public virtual ICollection<FlowDetail> FlowDetails { get; set; } = new List<FlowDetail>();

    public virtual FlowName? FlowName { get; set; }
}
