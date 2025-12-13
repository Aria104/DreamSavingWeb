using System;
using System.Collections.Generic;

namespace DreamSavingWeb.Models;

public partial class Dream
{
    public int DreamId { get; set; }

    public int UserId { get; set; }

    public string DreamName { get; set; } = null!;

    public decimal TargetAmount { get; set; }

    public DateOnly Deadline { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? Status { get; set; }

    public virtual ICollection<SavingRecord> SavingRecords { get; set; } = new List<SavingRecord>();

    public virtual User User { get; set; } = null!;
}
