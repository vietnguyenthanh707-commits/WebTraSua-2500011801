using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebTraSua.Models
{
    public class CartItem
    {
        public int MaSP { get; set; }
        public string TenSanPham { get; set; }
        public int DonGia { get; set; }
        public int SoLuong { get; set; }
        public int ThanhTien
        {
            get { return DonGia * SoLuong; }
        }
    }
}