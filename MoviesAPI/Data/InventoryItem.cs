using System;
using System.Collections.Generic;

namespace MoviesAPI.Data;

public partial class InventoryItem
{
    public int ItemId { get; set; }

    public string Name { get; set; } = null!;

    public string? Sku { get; set; }

    public string? Description { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public int WarehouseId { get; set; }

    public int? CategoryId { get; set; }

    public int? MinStockLevel { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual Category? Category { get; set; }

    public virtual ICollection<PurchaseOrderItem> PurchaseOrderItems { get; set; } = new List<PurchaseOrderItem>();

    public virtual ICollection<Return> Returns { get; set; } = new List<Return>();

    public virtual ICollection<SalesOrderItem> SalesOrderItems { get; set; } = new List<SalesOrderItem>();

    public virtual ICollection<StockAdjustmentLog> StockAdjustmentLogs { get; set; } = new List<StockAdjustmentLog>();

    public virtual ICollection<TransferRecord> TransferRecords { get; set; } = new List<TransferRecord>();

    public virtual Warehouse Warehouse { get; set; } = null!;
}
