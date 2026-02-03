using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Responses
{
    public class OrderResponseDto
    {
      
            public Guid Id { get; set; }
            public string CustomerName { get; set; } = string.Empty;
            public decimal TotalPrice { get; set; }
        
    }
}
