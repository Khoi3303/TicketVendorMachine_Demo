using Microsoft.AspNetCore.Mvc;
using TicketVendorMachine_Demo.Models;
using System;
using System.Linq;

namespace TicketVendorMachine_Demo.Controllers
{
    public class TicketController : Controller
    {
        private readonly TVMContext _context;

        public TicketController(TVMContext context)
        {
            _context = context;
        }

        // 1. Hiển thị form mua vé (Input Form)
        public IActionResult Index()
        {
            return View();
        }

        // 2. Xử lý khi bấm nút Thanh Toán
        [HttpPost]
        public IActionResult ProcessPayment(string destination, decimal price, string paymentMethod)
        {
            // Tạo vé mới
            var transaction = new TicketTransaction
            {
                Destination = destination,
                Price = price,
                PaymentMethod = paymentMethod,
                TransactionDate = DateTime.Now
            };

            // Lưu vào SQL Server
            _context.TicketTransactions.Add(transaction);
            _context.SaveChanges();

            // Chuyển sang trang in vé
            return RedirectToAction("Receipt", new { id = transaction.Id });
        }

        // 3. Hiển thị vé đã in (Output Report)
        public IActionResult Receipt(int id)
        {
            var ticket = _context.TicketTransactions.FirstOrDefault(t => t.Id == id);
            if (ticket == null) return NotFound();

            return View(ticket);
        }
    }
}