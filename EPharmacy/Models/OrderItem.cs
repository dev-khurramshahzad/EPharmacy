using System;
using System.Collections.Generic;

namespace EPharmacy.Models;

public partial class OrderItem
{
    public int OrderItemId { get; set; }


    public int? MedicineFid { get; set; }

    public int Quantity { get; set; }
   

    public decimal Price { get; set; }

    public string? ImageUrl { get; set; }

    public string? Status { get; set; }

    public virtual Medicine? MedicineF { get; set; }

    public int OrderFid { get; set; }
    public virtual Order OrderF { get; set; }

}
