using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class BlendingSpec
{
    public Guid Id { get; set; }

    /// <summary>
    /// From Tabel QCBlending
    /// </summary>
    public Guid? BlendingId { get; set; }

    /// <summary>
    /// From Tabel Master Spec
    /// </summary>
    public Guid? SpecId { get; set; }

    public string? Result { get; set; }
}
