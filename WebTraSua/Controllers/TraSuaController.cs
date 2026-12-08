using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebTraSua.Models;

namespace WebTraSua.Controllers
{
    public class TraSuaController : Controller
    {
        WebTraSuaEntities db = new WebTraSuaEntities();

        private List<CartItem> LayGioHang()
        {
            List<CartItem> gioHang = Session["GioHang"] as List<CartItem>;
            if (gioHang == null)
            {
                gioHang = new List<CartItem>();
                Session["GioHang"] = gioHang;
            }
            return gioHang;
        }

        // 1. Màn hình danh sách sản phẩm
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["User"] == null)
            {
                filterContext.Result = RedirectToAction("Login", "Account");
                return;
            }
            base.OnActionExecuting(filterContext);
        }
        public ActionResult Index()
        {
            var dsSanPham = db.SanPham.ToList();
            ViewBag.TongSoLuong = LayGioHang().Sum(x => x.SoLuong);
            return View(dsSanPham);
        }

        // 2. Màn hình chi tiết sản phẩm
        public ActionResult ChiTiet(int id)
        {
            var sp = db.SanPham.FirstOrDefault(s => s.MaSP == id);
            if (sp == null) return HttpNotFound();
            ViewBag.TongSoLuong = LayGioHang().Sum(x => x.SoLuong);
            return View(sp);
        }

        // Thêm sản phẩm vào giỏ hàng
        public ActionResult ThemVaoGio(int id)
        {
            var sp = db.SanPham.FirstOrDefault(s => s.MaSP == id);
            if (sp != null)
            {
                List<CartItem> gioHang = LayGioHang();
                CartItem item = gioHang.FirstOrDefault(x => x.MaSP == id);
                if (item == null)
                {
                    gioHang.Add(new CartItem
                    {
                        MaSP = sp.MaSP,
                        TenSanPham = sp.TenSanPham,
                        DonGia = sp.DonGia,
                        SoLuong = 1
                    });
                }
                else
                {
                    item.SoLuong++;
                }
            }
            return RedirectToAction("GioHang");
        }

        // Bỏ từng sản phẩm khỏi giỏ hàng
        public ActionResult XoaKhoiGio(int id)
        {
            List<CartItem> gioHang = LayGioHang();
            CartItem item = gioHang.FirstOrDefault(x => x.MaSP == id);
            if (item != null)
            {
                gioHang.Remove(item);
            }
            return RedirectToAction("GioHang");
        }

        // 3. Màn hình giỏ hàng
        public ActionResult GioHang()
        {
            List<CartItem> gioHang = LayGioHang();
            ViewBag.TongTien = gioHang.Sum(x => x.ThanhTien);
            return View(gioHang);
        }

        // 4. Màn hình hóa đơn (sau khi thanh toán)
        public ActionResult ThanhToan()
        {
            List<CartItem> gioHang = LayGioHang();
            if (gioHang.Count == 0)
            {
                return RedirectToAction("Index");
            }

            ViewBag.TongTien = gioHang.Sum(x => x.ThanhTien);
            Session["GioHang"] = null;
            return View("HoaDon", gioHang);
        }
    }
}