using System;
using System.Collections.Generic;

namespace MoviesAPI.Data;

public partial class Warehouse
{
    public int WarehouseId { get; set; }

    public string Name { get; set; } = null!;

    public string? Location { get; set; }

    public string? ContactNumber { get; set; }

    public string? ManagerName { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();

    public virtual ICollection<TransferRecord> TransferRecordFromWarehouses { get; set; } = new List<TransferRecord>();

    public virtual ICollection<TransferRecord> TransferRecordToWarehouses { get; set; } = new List<TransferRecord>();
}
