using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace Session_14.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // Non-nullable fix
        public decimal Price { get; set; }
        public int CategoryId { get; set; }

        // Navigation properties
        public Category Category { get; set; } = null!;
        public List<OrderDetails> OrderDetails { get; set; } = new List<OrderDetails>();
    }

}
