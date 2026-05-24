using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class Mesin
{
    public Guid Id { get; set; }

    public string? MesinName { get; set; }

    public byte[]? Note { get; set; }
}
