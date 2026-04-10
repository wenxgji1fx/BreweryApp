using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BreweryApp.Models
{
    public class OrderItem
    {
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }

        public override string ToString()
        {
            return $"Партия ID: {ProductId} | Количество: {Quantity}";
        }
    }
}
