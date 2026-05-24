using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class SoRevHistory
{
    public Guid Id { get; set; }

    public string? SoNo { get; set; }

    public string? ProductCode { get; set; }

    public DateTime? SubmitDate { get; set; }

    public string? Note { get; set; }

    public bool? IsDelete { get; set; }

    /// <summary>
    /// Jika diperlukan sebagai Draft
    /// </summary>
    public bool? IsDraft { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
