using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class FlowDetail
{
    public Guid Id { get; set; }

    public Guid? FlowHdId { get; set; }

    public Guid? UserId { get; set; }

    public virtual FlowHeader? FlowHd { get; set; }

    public virtual User? User { get; set; }
}
