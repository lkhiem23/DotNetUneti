using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeHoaiKhiem_21103100327_DHTI15A5HN.Controllers
{
    public class HelloController : Controller
    {
        // GET: Hello
        public string Index()
        {
            return "Tôi là view Index" ;
        }
        public string Welcome(string name , int id = 1)
        {
            return HttpUtility.HtmlEncode("Hello " + name + ", ID is: "+ id);
        }

        //ax^2 + bx +c = 0

        public string Ptrinhbac2(decimal a, decimal b, decimal c) {
            string kq = $"Phương trình {a}x^2 + {b}x + {c} = 0 \n";

            //code giai
            if (a == 0)
            {
                if (b == 0)
                {
                    if (c == 0)
                    {
                        kq += "Phương trình có vô số nghiệm.";
                    }
                    else
                    {
                        kq += "Phương trình vô nghiệm.";
                    }
                }
                else
                {
                    decimal x = -c / b;
                    kq += $"Phương trình bậc nhất có nghiệm: x = {x}";
                }
            }
            else
            {
                // Tính delta
                decimal delta = b * b - 4 * a * c;

                if (delta < 0)
                {
                    kq += "Phương trình vô nghiệm.";
                }
                else if (delta == 0)
                {
                    decimal x = -b / (2 * a);
                    kq += $"Phương trình có nghiệm kép: x1 = x2 = {x}";
                }
                else
                {
                    decimal x1 = (-b + (decimal)Math.Sqrt((double)delta)) / (2 * a);
                    decimal x2 = (-b - (decimal)Math.Sqrt((double)delta)) / (2 * a);
                    kq += $"Phương trình có hai nghiệm phân biệt: x1 = {x1}, x2 = {x2}";
                }
            }

            return kq;

        }
    }
}