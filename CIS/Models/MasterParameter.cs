using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class MasterParameter
{
    public Guid Id { get; set; }

    /// <summary>
    /// Nama Parameter: Acid, Iodine Value, Titer, Moisture, Colour, Fatty Acid, Dll
    /// </summary>
    public string? Parameter { get; set; }

    public string? Note { get; set; }

    /// <summary>
    /// Soft Delete
    /// </summary>
    public bool? IsDelete { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<ProductParameter> ProductParameters { get; set; } = new List<ProductParameter>();
}
