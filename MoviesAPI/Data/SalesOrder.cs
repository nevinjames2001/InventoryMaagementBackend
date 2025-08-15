using System;
using System.Collections.Generic;

namespace MoviesAPI.Data;

public partial class SalesOrder
{
    public int Soid { get; set; }

    public string CustomerName { get; set; } = null!;

    public DateTime? OrderDate { get; set; }

    public string? Status { get; set; }

    public decimal? TotalAmount { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual ICollection<Return> Returns { get; set; } = new List<Return>();

    public virtual ICollection<SalesOrderItem> SalesOrderItems { get; set; } = new List<SalesOrderItem>();
}
