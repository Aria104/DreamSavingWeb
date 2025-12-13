using System;
using System.Collections.Generic;

namespace DreamSavingWeb.Models;

public partial class SavingRecord
{
    public int RecordId { get; set; }

    public int DreamId { get; set; }

    public decimal Amount { get; set; }

    public DateTime? SavedAt { get; set; }

    public string? Note { get; set; }

    public virtual Dream Dream { get; set; } = null!;
}
