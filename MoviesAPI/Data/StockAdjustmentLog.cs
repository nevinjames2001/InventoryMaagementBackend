using System;
using System.Collections.Generic;

namespace MoviesAPI.Data;

public partial class StockAdjustmentLog
{
    public int LogId { get; set; }

    public int ItemId { get; set; }

    public int OldQuantity { get; set; }

    public int NewQuantity { get; set; }

    public string? Reason { get; set; }

    public string? AdjustedBy { get; set; }

    public DateTime? AdjustedDate { get; set; }

    public virtual InventoryItem Item { get; set; } = null!;
}
