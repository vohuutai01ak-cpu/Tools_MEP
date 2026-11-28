using System.Collections.Generic;
using HT2.Core.KhoiLuong;
using Xunit;

namespace HT2.Core.Tests
{
    public sealed class TraTuyenKLTests
    {
        [Fact]
        public void TraTheoHeCoOngVaTenTiengViet()
        {
            var ong = new NutKL
            {
                Id = 10, Loai = LoaiNutKL.Ong, TenHe = "Hồi tầng 7", VietTatLoaiHe = "RAD",
                HinhOng = HinhCong.ChuNhat, RongMm = 800, CaoMm = 350,
            };
            var muc = new MucKL { Ten = "129 (phần 2)" };
            muc.Dong.Add(new DongKL().Them(10));
            var t = Assert.Single(TuyenTraKL.Lap(new[] { muc }, new[] { ong }));
            Assert.Equal("RAD · 129 (phần 2)", t.TieuDe);
            Assert.True(t.Khop("rad hoi tang 7   800x350"));
            Assert.True(t.Khop("129 phan"));
            Assert.False(t.Khop("sad 800x350"));

            muc.Ten = "Ống hồi AHU 2.1";
            Assert.True(t.Khop("ong hoi ahu 2.1"));
        }

        [Fact]
        public void TraDuocPhanTuKhongRaDongVaThietBiDauNoi()
        {
            var ong = new NutKL { Id = 10, Loai = LoaiNutKL.Ong };
            var bich = new NutKL { Id = 20, Loai = LoaiNutKL.Bich };
            var may = new NutKL { Id = 30, Loai = LoaiNutKL.ThietBi, TenThietBi = "AHU 1.2.3" };
            NoiKL.Noi(bich.Them(new CongKL()), may.Them(new CongKL()));
            var a = new MucKL { Ten = "129" };
            a.Dong.Add(new DongKL().Them(10));
            a.IdTuyen.Add(20);
            var b = new MucKL { Ten = "129 (phần 2)" };
            b.Dong.Add(new DongKL().Them(40));
            var danhSach = TuyenTraKL.Lap(new[] { a, b }, new List<NutKL> { ong, bich, may });

            Assert.True(danhSach[0].PhanTu.SetEquals(new long[] { 10, 20, 30 }));
            Assert.True(danhSach[0].Khop("ahu 1.2.3"));
            Assert.False(danhSach[1].Khop("ahu 1.2.3"));
            Assert.DoesNotContain(30, danhSach[1].PhanTu);
        }
    }
}
