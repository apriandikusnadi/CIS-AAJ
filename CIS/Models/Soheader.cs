using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class Soheader
{
    public Guid Id { get; set; }

    public string? SoNo { get; set; }

    public string? ContNo { get; set; }

    public DateTime? SoDate { get; set; }

    public Guid? BuyerId { get; set; }

    public bool? IsDelete { get; set; }

    /// <summary>
    /// Id from FlowHeader
    /// </summary>
    public Guid? FlowId { get; set; }

    /// <summary>
    /// Untuk Status Revisi Number
    /// </summary>
    public int? RevNo { get; set; }

    /// <summary>
    /// saat di submit by originator
    /// </summary>
    public DateTime? RevDate { get; set; }

    /// <summary>
    /// D = Draft, S = Submit, A = Approve , R = Revisi, Cancel/Reject = C,  O = Obsolete, V = Void
    /// </summary>
    public string? ApvCode { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<Sodetail> Sodetails { get; set; } = new List<Sodetail>();
}
