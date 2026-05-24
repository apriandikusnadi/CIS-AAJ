using System;
using System.Collections.Generic;

namespace CIS.Models;

public partial class UserTask
{
    public Guid Id { get; set; }

    /// <summary>
    /// Tanggal saat mendapatkan task
    /// </summary>
    public DateTime? TaskDate { get; set; }

    /// <summary>
    /// Taskno ini bisa dari No SO atau No COA
    /// </summary>
    public string? TaskNo { get; set; }

    /// <summary>
    /// User Pemberi Task
    /// </summary>
    public Guid? SubmittedId { get; set; }

    /// <summary>
    /// User Penerima Task
    /// </summary>
    public Guid? UserId { get; set; }

    /// <summary>
    /// pilihan SO atau COA
    /// </summary>
    public string? TaskType { get; set; }

    public virtual User? Submitted { get; set; }

    public virtual User? User { get; set; }
}
