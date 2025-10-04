using _29_LeHoaiKhiem_171024.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _29_LeHoaiKhiem_171024.Controllers
{
    public class GiaiBaiToanController : Controller
    {
        // GET: GiaiBaiToan
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Truyen1DoiTuong()
        {
            var user = new Users
            {
                Id = 1,
                Name = "Khiêm",
                Address = "Thái Nguyên",
                Email = "khiemletn612@gmail.com",
                Gender = true,
                Password = "098765"
            };
            // ViewBag.user = user;

            return View(user);
        }
        public ActionResult Truyen1TapDoiTuong()
        {
            var users = new List<Users>
            {
                new Users
                {
                Id = 1,
                Name = "Khiêm",
                Address = "Thái Nguyên",
                Email = "khiem@gmail.com",
                Gender = true,
                Password = "4673452"
                },

                new Users
                {
                Id = 2,
                Name = "Lê",
                Address = "Thái Nguyên",
                Email = "le@gmail.com",
                Gender = true,
                Password = "123456"
                },

                new Users
                {
                Id = 3,
                Name = "Hoài",
                Address = "Thái Nguyên",
                Email = "hoai@gmail.com",
                Gender = false,
                Password = "098765"
                },
            };


            ViewBag.users = users;

            return View();
        }
    }
}