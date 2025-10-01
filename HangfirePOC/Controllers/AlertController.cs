using Hangfire;
using HangfirePOC.Services;
using System.Collections.Generic;
using System.Web.Mvc;

namespace HangfirePOC.Controllers
{
    public class AlertController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CreateAlert(string message)
        {
            var recipients = new List<string>
            {
                "user1@mail.com",
                "user2@mail.com",
                "user3@mail.com",
                "user2@mail.com" // duplicate for demo
            };

            // Queue background job
            BackgroundJob.Enqueue<AlertService>(x => x.SendAlerts(recipients, message, null));

            TempData["msg"] = "📢 Alert job started! Check /hangfire dashboard for progress.";
            return RedirectToAction("Index");
        }
    }
}
