using System;
using System.Collections.Generic;

namespace MoviesAPI.Data;

public partial class PurchaseOrderItem
{
    public int PoitemId { get; set; }

    public int Poid { get; set; }

    public int ItemId { get; set; }

    public int QuantityOrdered { get; set; }

    public decimal UnitPrice { get; set; }

    public virtual InventoryItem Item { get; set; } = null!;

    public virtual PurchaseOrder Po { get; set; } = null!;
}
