using DataAccessLayer.IRepository;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventApp.Controllers
{
    public class EventOpsController : Controller
    {
        public readonly IEvents _ievent;

        public EventOpsController(IEvents ievent)
        {
            _ievent = ievent;
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Event data)
        {
            if (ModelState.IsValid)
            {
                await _ievent.CreateEvent(data);
                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> Index()
        {
            var res = await _ievent.ViewAllEvents();
            return View(res);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int EventId)
        {
            var res = await _ievent.ViewEventById(EventId);
            return View(res);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Event data)
        {
            if (ModelState.IsValid)
            {
                await _ievent.UpdateEvent(data);
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int EventId)
        {
            var res = await _ievent.ViewEventById(EventId);
            return View(res);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm(int EventId)
        {
            await _ievent.DeleteEvent(EventId);
            return RedirectToAction("Index");
        }
    }
}
