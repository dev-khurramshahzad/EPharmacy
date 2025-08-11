using System;
using System.Collections.Generic;

namespace EPharmacy.Models;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int? OrderFid { get; set; }

    public string? PaymentMethod { get; set; }

    public string? PaymentStatus { get; set; }

    public DateTime? PaidAt { get; set; }

    public string? ImageUrl { get; set; }

    public string? Status { get; set; }

    public virtual Order? OrderF { get; set; }
}
