using System;
using API_PRIMECRM.Domain.Models.Masters;

namespace API_PRIMECRM.Domain.DTOs.Finance;

public class AdsTransactionDto
{
        public DateOnly Date { get; set; }
        public int Duration { get; set; } //Dias que durara el pago publicitario
        public decimal DailyAmount { get; set; }
        public string? Descripcion { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public bool Paid { get; set; } = false; // Para saber si se descuenta o no se descuenta del capital aun
        
}
