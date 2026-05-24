using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class Buyer
{
    public Guid Id { get; set; }

    public string? BuyerName { get; set; }

    public string? Location { get; set; }

    /// <summary>
    /// Soft delete
    /// </summary>
    public bool? IsDelete { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
