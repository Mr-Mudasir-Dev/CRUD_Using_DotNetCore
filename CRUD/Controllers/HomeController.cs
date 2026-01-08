using System.Diagnostics;
using CRUD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUD.Controllers
{
    public class HomeController : Controller
    {
        private MyDbContext db;
        private IWebHostEnvironment env;
        public HomeController(MyDbContext _db, IWebHostEnvironment _env)
        {
            db = _db;
            env = _env;
        }

        // <--------Book Crud Start-------->  Book Crud End Line 110

        // All Show Record Page (Main Page)
        public IActionResult Index()
        {
            return View(db.Cruds.ToList());
        }

        // Add Book Page 
        public IActionResult CreateBook()
        {
            return View();
        }

        // Create New Book & Navigate to Index Page
        [HttpPost]
        public IActionResult CreateBook(Crud crud, IFormFile Image)
        {
            if(Image != null)
            {
                var filename = Path.GetFileName(Image.FileName);
                var filepath = Path.Combine(env.WebRootPath, "Crud_Img", filename);
                using (var fs = new FileStream(filepath, FileMode.Create))
                {
                    Image.CopyTo(fs);
                }
                crud.Image = filename;
            }
            db.Cruds.Add(crud);
            db.SaveChanges();
            return RedirectToAction("CreateBook");
        }

        // Edit Book Page
        public IActionResult BookEdit(int id)
        {
            var edit = db.Cruds.Find(id);
            return View(edit);
        }

        // Edit Record And Update Database
        [HttpPost]
        public IActionResult BookEdit(Crud crud,IFormFile Image,int id)
        {
            // Agar Img New Select. Data Update Nhi To Purani Img Show
            if(Image != null && Image.Length > 0)
            {
                var filename = Path.GetFileName(Image.FileName);
                var filepath = Path.Combine(env.WebRootPath, "Crud_Img", filename);
                using(var fs = new FileStream(filepath, FileMode.Create))
                {
                    Image.CopyTo(fs); 
                    crud.Image = filename;
                }
            }
            else
            {
                // Chack Old Photo Exist In Record
                var oldimg = db.Cruds.AsNoTracking().FirstOrDefault(c => c.Id == id);
                if (oldimg != null)
                {
                    crud.Image = oldimg.Image;
                }
            }
            db.Cruds.Update(crud);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // Book Detail Page
        public IActionResult BookDetail(int id)
        {
            var edit = db.Cruds.Find(id);
            return View(edit);
        }

        // Book Delete Page
        public IActionResult BookDeletePermission(int id)
        {
            var edit = db.Cruds.Find(id);
            return View(edit);
        }

        //Book Delete Confirm & Navigate To Index
        public IActionResult DeleteConfirm(int id)
        {
            var Delete = db.Cruds.Find(id);
            db.Cruds.Remove(Delete);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // <--------Book Crud End-------->  Book Crud start Line 18



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
