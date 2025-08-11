using System;
using System.Collections.Generic;

namespace EPharmacy.Models
{
    public partial class Medicine
    {
        public int MedicineId { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

  
        public decimal Price { get; set; }

        public int? Stock { get; set; }

        public string? RequiresPrescription { get; set; }

        public string? ImageUrl { get; set; }

        public string? Status { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int CategoryFid { get; set; }

        public int CompanyFid { get; set; }
   
        public virtual Category? CategoryF { get; set; }
        public virtual Company? CompanyF { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
