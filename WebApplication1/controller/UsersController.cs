using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
namespace WebApplication1.controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        MyDataContext db = new MyDataContext();
        [HttpGet]
        public List<Users> GetAllUsers()
        {
            return db.Users.ToList();

        }
        [HttpPost]
        public void AddUsers(Users User)
        {
            db.Users.Add(User);
            db.SaveChanges();
        }
        [HttpPut]
        public void UpdateUsers(Users User)
        {
            Users u=db.Users.FirstOrDefault(x => x.Id == User.Id);   
            u.NumUsers = User.NumUsers;
            u.FirstName = User.FirstName;
            u.LastName = User.LastName;
            u.Email = User.Email;
            u.PasswordHash = User.PasswordHash;
            u.Role = User.Role;
            u.Phone = User.Phone;
            u.Status = User.Status;
            db.Users.Update(u);
            db.SaveChanges();
        }



        [HttpPut("delete")]
        public void deleteusers(int codeusers)
        {
            Users user = db.Users.FirstOrDefault(user => user.NumUsers == codeusers);
            user.Status = false;
            db.Users.Update(user);
            db.SaveChanges();
        }
    }
}
