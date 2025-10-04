using System.Web;
using System.Web.Mvc;

namespace _29_LeHoaiKhiem_21103100327_DHTI15A5HN
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
