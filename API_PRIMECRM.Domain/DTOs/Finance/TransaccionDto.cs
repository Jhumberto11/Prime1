using API_PRIMECRM.Domain.Models.Finances.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace API_PRIMECRM.Domain.DTOs.Finance
{
    public class TransaccionDto
    {
        public string Descriptions { get; set; } = string.Empty;
        public CategoryTransaction Category { get; set; }
        public decimal Amount { get; set; }
        public TypeTransaction TypeTransaction { get; set; }
        public Status Status { get; set; } = Status.Pending;
        
    }
}
