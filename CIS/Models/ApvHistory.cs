using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class ApvHistory
{
    public Guid Id { get; set; }

    /// <summary>
    /// dari pengajuan SO atau COA
    /// </summary>
    public Guid? RequestId { get; set; }

    public Guid? UserId { get; set; }

    /// <summary>
    /// Id from FlowHeader
    /// </summary>
    public Guid? FlowHdId { get; set; }

    /// <summary>
    /// A=Approve, R=Reject, C=Cancel
    /// </summary>
    public string? ApvStatus { get; set; }

    public DateTime? ApvDate { get; set; }

    public string? Comment { get; set; }

    public int? Sequence { get; set; }
}
