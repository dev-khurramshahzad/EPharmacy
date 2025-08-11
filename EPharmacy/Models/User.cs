using System;
using System.Collections.Generic;

namespace EPharmacy.Models;

public partial class User
{
    public int UserId { get; set; }
        public string FullName { get; set; }

        public string Email { get; set; }
        public string Password { get; set; }

        // Add any other fields (e.g., Role, CreatedAt, etc.)
    public string? Phone { get; set; }

    public string? Address { get; set; }

    public string? Role { get; set; }

    public string? ImageUrl { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}
