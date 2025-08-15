using System;
using System.Collections.Generic;

namespace MoviesAPI.Data;

public partial class SalesOrderItem
{
    public int SoitemId { get; set; }

    public int Soid { get; set; }

    public int ItemId { get; set; }

    public int QuantitySold { get; set; }

    public decimal UnitPrice { get; set; }

    public virtual InventoryItem Item { get; set; } = null!;

    public virtual SalesOrder So { get; set; } = null!;
}
