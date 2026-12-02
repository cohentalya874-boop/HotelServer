using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
namespace WebApplication1.controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        MyDataContext db = new MyDataContext();
        [HttpGet]
        public List<Reviews> GetAllReviews()
        {
            return db.Reviews.ToList();

        }
        [HttpPost]
        public void AddReviews(Reviews Review)
        {
            db.Reviews.Add(Review);
            db.SaveChanges();
        }
        [HttpPut]
        public void UpdateReviews(Reviews R)
        {
            Reviews R1 = db.Reviews.FirstOrDefault(x => x.ReviewId == R.ReviewId);
            R1.ReviewId = R.ReviewId;
            R1.Rating = R.Rating;
            R1.Comment = R.Comment;
            R1.CreatedAt = R.CreatedAt;
            R1.Status = R.Status;
            db.Reviews.Update(R);
            db.SaveChanges();
        }

        [HttpPut("delete")]
        public void deleteReviews(int codereview)
        {
            Reviews R = db.Reviews.FirstOrDefault(R => R.ReviewId == codereview);
            R.Status = false;
            db.Reviews.Update(R);
            db.SaveChanges();
        }
    }
}


