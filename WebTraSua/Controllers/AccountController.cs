using System.Linq;
using System.Web.Mvc;
using WebTraSua.Models;

namespace WebTraSua.Controllers
{
    public class AccountController : Controller
    {
        private WebTraSuaEntities db = new WebTraSuaEntities();

        [HttpGet]
        public ActionResult Login()
        {
            if (Session["User"] != null)
            {
                return RedirectToAction("Index", "TraSua");
            }
            return View();
        }

        [HttpPost]
        public ActionResult Login(string tenDangNhap, string matKhau)
        {
            var user = db.TaiKhoan.FirstOrDefault(u => u.TenDangNhap == tenDangNhap && u.MatKhau == matKhau);
            if (user != null)
            {
                Session["User"] = user;
                Session["TenDangNhap"] = user.TenDangNhap;
                return RedirectToAction("Index", "TraSua");
            }

            ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng!";
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}