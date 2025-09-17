using Microsoft.AspNetCore.Mvc;
using Session1.Models;
namespace Session1.Controllers
{
    //MVC Controller
    public class MovieController : Controller
    {
        // Action : public non-static method
        //Action :Have specific return type
        //ActionResult
        //        public string getmovie(int id)
        //        {
        //            return $"Get Move  with id{id}";
        //        }
        //public string Addmovie(int id)
        //        {
        //            return $"Get Move  with id{id}";
        ////        }
        //public ContentResult GetMovie(int id)
        //{
        //    var contentResult = new ContentResult
        //    {
        //        Content = $"Get Movie with id {id}",
        //        ContentType = "text/html",
        //        StatusCode = 200
        //    };
        ////    return contentResult;
        ////}
        //public RedirectResult GetMovie(int id)
        //{
        //    return Redirect("https://www.google.com");
        //}
        //public string Addmovie(int id)
        //{
        //    return $"Get Move  with id{id}";
        //}


        //Action Parameter Binding
        //1.Form
        //2.Segment
        //3.Query Parms
        //4.File
        public IActionResult GetMovie(Movies movie)
        {
            return Content($"Get Movie with id {movie.id}, Name={movie.Name}", contentType: "text/html");
        }


    }
}
