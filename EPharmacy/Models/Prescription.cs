using System;
using System.Collections.Generic;

namespace EPharmacy.Models;

public partial class Prescription
{
    public int PrescriptionId { get; set; }

    public int? UserFid { get; set; }

    public string FileUrl { get; set; } = null!;

    public string? Status { get; set; }

    public string? ImageUrl { get; set; }

    public DateTime? UploadedAt { get; set; }

    public virtual User? UserF { get; set; }
}
