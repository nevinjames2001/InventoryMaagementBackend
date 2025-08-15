using System;
using System.Collections.Generic;

namespace MoviesAPI.Data;

public partial class PurchaseOrder
{
    public int Poid { get; set; }

    public int SupplierId { get; set; }

    public DateTime? OrderDate { get; set; }

    public DateTime? ExpectedDelivery { get; set; }

    public string? Status { get; set; }

    public decimal? TotalAmount { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual ICollection<PurchaseOrderItem> PurchaseOrderItems { get; set; } = new List<PurchaseOrderItem>();

    public virtual Supplier Supplier { get; set; } = null!;
}
