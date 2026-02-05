using System;
using System.Collections.Generic;
using System.Text;

namespace CodingPractice.Core.Objects
{
    public class OrderItem
    {
        public string Name { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }

}
