using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class SoAttachment
{
    public Guid Id { get; set; }

    public Guid? SoHdId { get; set; }

    public Guid? SoDtId { get; set; }

    public string? OriFileName { get; set; }

    public string? PhyFileName { get; set; }

    public DateTime? UploadDate { get; set; }
}
