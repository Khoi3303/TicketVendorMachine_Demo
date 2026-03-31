using System;
using System.ComponentModel.DataAnnotations;

namespace TicketVendorMachine_Demo.Models
{
    public class TicketTransaction
    {
        [Key]
        public int Id { get; set; }
        public string Destination { get; set; }
        public decimal Price { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}