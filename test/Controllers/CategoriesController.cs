using Microsoft.AspNetCore.Mvc;
using test.Data;
using test.Models;

namespace test.Controllers
{
    public class CategoriesController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        public ViewResult Index()
        {
            var categories = context.Categories.ToList();
            return View("Index", categories);
        }
        public ViewResult Details(int id)
        {
           var category = context.Categories.Find(id);
              return View("Details", category);
        }
        public ViewResult Create()
        {
            return View("Create");
        }
        public IActionResult Store(Category request)
        {
            if (ModelState.IsValid)
            {
                context.Categories.Add(request);
                context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View("Create",request);
        }
        public RedirectToActionResult Delete(int id)
        {
            var category = context.Categories.Find(id);
            context.Categories.Remove(category);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
        public ViewResult Edit(int id)
        {
            var category = context.Categories.Find(id);
            if (category == null)
            {
                return View("NotFound!!"); 
            }
            return View("Edit", category);
        }
        public IActionResult Update(Category request)
        {
            if (ModelState.IsValid)
            {
                context.Categories.Update(request);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Edit", request);
        }
    }
}
