using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ozon.Controllers
{
    public class AdminOrderController : Controller
    {
        // GET: AdminOrderController
        public ActionResult Index()
        {
            return View();
        }

        // GET: AdminOrderController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: AdminOrderController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AdminOrderController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AdminOrderController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AdminOrderController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AdminOrderController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AdminOrderController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
