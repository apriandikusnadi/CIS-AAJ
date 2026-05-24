using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class ProductParameter
{
    public Guid Id { get; set; }

    /// <summary>
    /// Id dari tabel Product
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// Id dari tabel MasterParameter
    /// </summary>
    public Guid? ParamId { get; set; }

    /// <summary>
    /// Id dari tabel MasterUnit
    /// </summary>
    public Guid? UnitId { get; set; }

    /// <summary>
    /// Id dari tabel MasterMethod
    /// </summary>
    public Guid? MethodId { get; set; }

    /// <summary>
    /// Id dari tabel MasterSpec
    /// </summary>
    public Guid? SpecId { get; set; }

    public virtual MasterMethod? Method { get; set; }

    public virtual MasterParameter? Param { get; set; }

    public virtual Product? Product { get; set; }

    public virtual MasterSpec? Spec { get; set; }

    public virtual MasterUnit? Unit { get; set; }
}
