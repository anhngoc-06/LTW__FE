using System;
using System.Collections.Generic;
using System.EnterpriseServices;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTW_WEBBANTHUOC_.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult WebBanThuoc()
        {
            return View();
        }
        public ActionResult OrihiroGlucosamine()
        {
            return View();
        }
        public ActionResult EnsureGold()
        {

            return View();
        }
        public ActionResult EnsureGoldAbbott()
        {
            return View();
        }
        public ActionResult EnsureOriginal()
        {
            return View();
        }
        public ActionResult Pregnacare()
        {
            return View();
        }
        public ActionResult SiroBrauer()
        {
            return View();
        }
        public ActionResult LineaBon()
        {
            return View();
        }
        public ActionResult SuaAnleneGold()
        {
            return View();
        }
        public ActionResult SuaAnleneTotal()
        {
            return View();
        }
        public ActionResult SuaBoostOptimum()
        {
            return View();
        }
        public ActionResult SuaBotGlucernaAbbott()
        {
            return View();
        }
        public ActionResult Thucphambaovesuckhoe()
        {
            return View();
        }
        public ActionResult VienNen()
        {
            return View();
        }
        public ActionResult VienUongOmexxel()
        {
            return View();
        }
        public ActionResult Login()
        {
            return View();
        }
        public ActionResult TrangGioHang()
        {
            return View();
        }
        
        [HttpGet]
        public ActionResult TrangGiaoHang()
        {
            return View();
        }

        // Nhận dữ liệu từ form giao hàng
        [HttpPost]
        public ActionResult TrangThanhToan(string HoTen, string DiaChi, decimal TongTien)
        {
            ViewBag.HoTen = HoTen;
            ViewBag.DiaChi = DiaChi;
            ViewBag.TongTien = TongTien;
            return View("TrangThanhToan");
        }

      
        [HttpGet]
        public ActionResult TrangThanhToan()
        {
            return View();
        }

        [HttpPost]
        public ActionResult XacNhanDonHang(FormCollection form)
        {
            string hoTen = form["HoTen"];
            string diaChi = form["DiaChi"];
            string tongTien = form["TongTien"];

            ViewBag.HoTen = hoTen;
            ViewBag.DiaChi = diaChi;
            ViewBag.TongTien = tongTien;
            ViewBag.ThongBao = "Đơn hàng của bạn đã được xác nhận thành công! 💚";
            return View();
        }



    }
}