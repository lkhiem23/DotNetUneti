using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeHoaiKhiem_21103100327_DHTI15A5HN.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewData["Message"] = "Họ tên của bạn";
            return View();
        }

        public ActionResult About()
        {
            ViewData["Message"] = "Giới thiệu bản thân của bạn";

            return View();
        }

        public ActionResult Contact()
        {
            ViewData["Message"] = "Thông tin liên hệ của bạn";

            return View();
        }
    }
}