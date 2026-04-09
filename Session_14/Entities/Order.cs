using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace Session_14.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public int CustomerId { get; set; }

        // Navigation properties
        public Customer Customer { get; set; } = null!;
        public List<OrderDetails> OrderDetails { get; set; } = new List<OrderDetails>();
    }
}
