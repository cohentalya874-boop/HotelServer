using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using WebApplication1.Models;
namespace WebApplication1.controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        MyDataContext db = new MyDataContext();
        [HttpGet]
        public List<Payments> GetAllPayments()
        {
            return db.Payments.ToList();

        }
        [HttpPost]
        public void AddPayments(Payments Payment)
        {
            db.Payments.Add(Payment);
            db.SaveChanges();
        }
        [HttpPut]
        public void UpdatePayments(Payments p)
        {
            Payments p1 = db.Payments.FirstOrDefault(x => x.PaymentsId == p.PaymentsId);
            p1.PaymentsId = p.PaymentsId;
            p1.BookingId = p.BookingId;
            p1.Amount = p.Amount;
            p1.PaymentStatus = p.PaymentStatus;
            p1.PaymentMethod = p.PaymentMethod;
            p1.PaymentDate = p.PaymentDate;
            db.Payments.Update(p);
            db.SaveChanges();
        }


        [HttpPut("delete")]
        public void deletePayments(int codepayment)
        {
            Payments p = db.Payments.FirstOrDefault(p => p.PaymentsId == codepayment);
            p.Status = false;
            db.Payments.Update(p);
            db.SaveChanges();
        }
    }
}
