using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;
using WebApplication1.Models;
namespace WebApplication1.controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelsController : ControllerBase
    {
        MyDataContext db = new MyDataContext();
        [HttpGet]
        public List<Hotels> GetAllHotels()
        {
            return db.Hotels.ToList();

        }
        [HttpPost]
        public void AddHotels(Hotels hotel)
        {
            db.Hotels.Add(hotel);
            db.SaveChanges();
        }
        [HttpPut]
        public void UpdateHotels(Hotels h)
        {
            Hotels h2 = db.Hotels.FirstOrDefault(x => x.IdHotel == h.IdHotel);
            h2.IdHotel = h.IdHotel;
            h2.HotelName = h.HotelName;
            h2.City = h.City;
            h2.Address = h.Address;
            h2.Stars = h.Stars;
            h2.Description = h.Description;
            h2.ImageUrl = h.ImageUrl;
            h2.Status = h.Status;
            db.Hotels.Update(h);
            db.SaveChanges();
        }


        [HttpPut("delete")]
        public void deleteHotels(int codehotel)
        {
            Hotels h = db.Hotels.FirstOrDefault(h => h.IdHotel == codehotel);
            h.Status = false;
            db.Hotels.Update(h);
            db.SaveChanges();
        }
    }   
}
