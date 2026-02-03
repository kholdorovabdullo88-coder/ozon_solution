using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Requests
{
    public class OrderRequestDto
    {
        public string CustomerName { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
        public Guid id { get; set; }
    }   
}
