using System;
using System.Collections.Generic;

namespace MoviesAPI.Data;

public partial class Return
{
    public int ReturnId { get; set; }

    public int Soid { get; set; }

    public int ItemId { get; set; }

    public int Quantity { get; set; }

    public DateTime? ReturnDate { get; set; }

    public virtual InventoryItem Item { get; set; } = null!;

    public virtual SalesOrder So { get; set; } = null!;
}
