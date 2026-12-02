using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;


namespace WebApplication1.controller
{
  [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        MyDataContext db = new MyDataContext();
        [HttpGet]
        public List<Bookings> GetAllBookings()
        {
            return db.Bookings.ToList();

        }
        [HttpGet("ByBooking")]
        public List<Bookings> GetAllBookingByHotel(int codeHotel)
        {
            return db.Bookings.Where(x => x.CodeHotel == codeHotel).ToList();
        }
        [HttpPost]
        public void AddBookings(Bookings codehotel)
        {
            db.Bookings.Add(codehotel);
            db.SaveChanges();
        }
        [HttpPut]
        public void UpdateBookings(Bookings b)
        {
            Bookings b2 = db.Bookings.FirstOrDefault(x => x.BookingId == b.BookingId);
            b2.UserId = b.UserId;
            b2.BookingStatus = b.BookingStatus;
            b2.Status = b.Status;
            b2.RoomId = b.RoomId;
            b2.CheckIn = b.CheckIn;
            b2.CheckOut = b.CheckOut;
            b2.CreatedAt = b.CreatedAt;
            b2.GuestsCount = b.GuestsCount;
            b2.TotalPrice = b.TotalPrice;
            b2.Status = b.Status;
            b2.CodeHotel = b.CodeHotel;
            db.Bookings.Update(b2);
            db.SaveChanges();
        }

        [HttpPut("delete")]
        public void deleteBookings(int codeBooking)
        {
            Bookings b = db.Bookings.FirstOrDefault(b => b.BookingId == codeBooking);
            b.Status = false;
            db.Bookings.Update(b);
            db.SaveChanges();
        }
    } 
}
