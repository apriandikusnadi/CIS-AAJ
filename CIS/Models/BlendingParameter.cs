using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class BlendingParameter
{
    public Guid Id { get; set; }

    /// <summary>
    /// Id From Tabel Blending
    /// </summary>
    public Guid? BlendingId { get; set; }

    /// <summary>
    /// Id From Tabel Master Parameter
    /// </summary>
    public Guid? ParamId { get; set; }

    public string? Result { get; set; }
}
