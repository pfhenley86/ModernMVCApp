using Microsoft.AspNetCore.Mvc;
using ModernMVCApp.Models;

namespace ModernMVCApp.Controllers
{
    public class ItemsController : Controller
    {
        public IActionResult Overview()
        {
            return View();
        }

        public IActionResult Edit(int id)
        {
            return View(id);
        }
        public IActionResult Delete(int id) {
            return View(id);
        }

        public IActionResult Update(int id)
        {
            return View(id);
        }
    }
}
