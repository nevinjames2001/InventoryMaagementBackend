using System;
using System.Collections.Generic;

namespace MoviesAPI.Data;

public partial class TransferRecord
{
    public int TransferId { get; set; }

    public int ItemId { get; set; }

    public int FromWarehouseId { get; set; }

    public int ToWarehouseId { get; set; }

    public int Quantity { get; set; }

    public DateTime? TransferDate { get; set; }

    public virtual Warehouse FromWarehouse { get; set; } = null!;

    public virtual InventoryItem Item { get; set; } = null!;

    public virtual Warehouse ToWarehouse { get; set; } = null!;
}
