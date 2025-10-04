using System.Web;
using System.Web.Mvc;

namespace LeHoaiKhiem_BTVN_Tuan4
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
