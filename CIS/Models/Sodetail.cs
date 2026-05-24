using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class Sodetail
{
    public Guid Id { get; set; }

    /// <summary>
    /// Id from tabel SOHeader
    /// </summary>
    public Guid? SoHdId { get; set; }

    public Guid? ProductId { get; set; }

    public string? Quantity { get; set; }

    /// <summary>
    /// Packing Size / Type
    /// </summary>
    public string? Packing { get; set; }

    /// <summary>
    /// Range date untuk stuffing
    /// </summary>
    public string? StuffingDate { get; set; }

    public string? Destination { get; set; }

    /// <summary>
    /// Special Condition
    /// </summary>
    public string? SpcConditon { get; set; }

    public string? Note { get; set; }

    public virtual Soheader? SoHd { get; set; }
}
