using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
namespace WebApplication1.controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        MyDataContext db = new MyDataContext();
        [HttpGet]
        public List<Rooms> GetAllRooms()
        {
            return db.Rooms.ToList();

        }
        [HttpPost]
        public void AddRooms(Rooms Room)
        {
            db.Rooms.Add(Room);
            db.SaveChanges();
        }

        [HttpPut]
        public void UpdateRooms(Rooms R)
        {
         Rooms p1 = db.Rooms.FirstOrDefault(x=> x.IdRoom ==R.IdRoom);
            p1.IdRoom = R.IdRoom;
            p1.HotelId = R.HotelId;
            p1.RoomNumber = R.RoomNumber;
            p1.RoomType = R.RoomType;
            p1.PricePerNight = R.PricePerNight;
            p1.Capacity = R.Capacity; 
            p1.ImageUrl = R.ImageUrl;
            p1.Status = R.Status;
            db.Rooms.Update(p1);   
            db.SaveChanges();
        }


        [HttpPut("delete")]
        public void deleteRooms(int coderoom)
        {
           Rooms R = db.Rooms.FirstOrDefault(R => R.IdRoom == coderoom);
            R.Status = false;
            db.Rooms.Update(R);
            db.SaveChanges();
        }
    }
}
