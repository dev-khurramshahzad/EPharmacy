using System;
using System.Collections.Generic;

namespace EPharmacy.Models;

public partial class Physician
{
    public int PhysicianId { get; set; }

    public string FullName { get; set; } = null!;

    public string? Gender { get; set; }

    public string? Specialization { get; set; }

    public string? Qualifications { get; set; }

    public int? ExperienceYears { get; set; }

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Address { get; set; }

    public string? AvailabilitySchedule { get; set; }

    public DateTime? CreatedAt { get; set; }
}
