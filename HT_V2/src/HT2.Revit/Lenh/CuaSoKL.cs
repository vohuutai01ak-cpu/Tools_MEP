using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;

using HT2.Core.KhoiLuong;
using HT2.Revit.Khung;
using RvDoc = Autodesk.Revit.DB.Document;
using RvId = Autodesk.Revit.DB.ElementId;

namespace HT2.Revit.Lenh
{
    /// <summary>Một dòng của bảng KL trong hộp thoại (tiêu đề mục khi <see cref="Dong"/> = null).</summary>
    internal sealed class HangKL : INotifyPropertyChanged
    {
        public MucKL Muc;
        public DongKL Dong;
        public Brush MauKhoi;
        bool _daKiem;

        public bool LaTieuDe => Dong == null;
        public bool CanKiem => Dong?.CanKiem != null;
        public bool DaKiem
        {
            get => _daKiem;
            set { if (_daKiem == value) return; _daKiem = value; Bao(nameof(DaKiem)); }
        }
        public string Stt => Dong == null ? "" : Dong.Stt.ToString(CultureInfo.InvariantCulture);
        public string Ma => Dong?.Ma ?? "";
        public string MoTa => Dong == null ? Muc.Ten : Dong.MoTa;
        public string D => MoTaKL.So(Dong?.D);
        public string E => MoTaKL.So(Dong?.E);
        public string F => MoTaKL.So(Dong?.F);
        public string G => MoTaKL.So(Dong?.G);
        public string H => MoTaKL.So(Dong?.H);
        public string I => MoTaKL.So(Dong?.I);
        public string J => MoTaKL.So(Dong?.J);
        public string K => MoTaKL.So(Dong?.K);
        public string L => MoTaKL.So(Dong?.L);
        public string N => Dong == null ? "" : MoTaKL.So(Dong.N);
        public string R => Dong?.R;
        public string T => Dong?.T;
        public string KieuMoiGhep { get; set; }
        public string GhiChu => Dong == null ? "" : Dong.CanKiem != null ? "⚠ " + Dong.CanKiem + (string.IsNullOrEmpty(Dong.U) ? "" : " · " + Dong.U) : Dong.U;
        /// <summary>Khoá giữ dấu tick khi xếp lại / làm mới (cùng phần tử + cùng diễn giải).</summary>
        public string Khoa => Dong == null ? "M|" + Muc.Khoa : string.Join(",", Dong.Ids) + "|" + Dong.Ma + "|" + Dong.MoTa;

        public event PropertyChangedEventHandler PropertyChanged;
        public void Bao(string ten) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(ten));
    }

    /// <summary>
    /// HỘP THOẠI BỐC KL (anh 23/11): danh sách KL đúng thứ tự sheet (mục → trục chính → khối nhánh), bấm dòng → chọn + zoom phần tử trong view đang mở,
    /// tick đã kiểm, lọc dòng cần kiểm, đổi thứ tự nhánh (lớn trước / dọc trục), làm mới theo mô hình, XUẤT EXCEL. Cửa sổ không chặn (anh vừa xem
    /// vừa xoay mô hình), giao diện cực quang của HT2.
    /// </summary>
    internal sealed class CuaSoKL : Window
    {
        static CuaSoKL _mo;

        /// <summary>Bộ thử: cửa sổ đang mở (chụp ảnh giao diện).</summary>
        internal static CuaSoKL DangMo => _mo;

        readonly BangMau _m;
        RvDoc _doc;
        KetQuaKL _kq;
        List<NutKL> _nut;
        TuyChonKL _tc;
        readonly TuyChonBocKL _tuyChon;
        string _phamVi;
        RvId _viewId;
        List<long> _chon;
        bool _quetVung;
        bool _diToiDong;
        bool _dangDoiPhamVi;
        List<TuyenTraKL> _tuyen = new List<TuyenTraKL>();
        TuyenTraKL _tuyenDangMo;
        HashSet<TuyenTraKL> _tuyenTheoMoHinh;
        readonly ObservableCollection<HangKL> _hang = new ObservableCollection<HangKL>();
        readonly Dictionary<string, bool> _tick = new Dictionary<string, bool>();
        ICollectionView _xem;
        DataGrid _luoi;
        readonly Dictionary<string, DataGridColumn> _cotBang = new Dictionary<string, DataGridColumn>(StringComparer.Ordinal);
        StackPanel _cay;
        TextBlock _oPhu, _oCamXuc, _oTrangThai;
        TextBox _oSheet, _tuKhoa;
        TextBlock _demTuyen, _tieuDeBang;
        Button _nutVeToanBo;
        ProgressBar _dangDoc;
        StackPanel _tienTrinh;
        TextBlock _phanTram;
        bool _coKetQua;
        Button _nutXuat, _nutThemSheet, _nutLamMoi;
        ToggleButton _locTatCa, _locKiem, _locChuaTick, _nhLon, _nhDoc;
        int _loc;   // 0 tất cả, 1 cần kiểm, 2 chưa tick
        bool _dangXuat;

        public static void Hien(Autodesk.Revit.UI.UIApplication app, RvDoc doc, KetQuaKL kq, List<NutKL> nut, TuyChonKL tc, TuyChonBocKL tuyChon, string phamVi,
            RvId viewId, List<long> chon, bool quetVung = false, bool giuCuaSo = false)
        {
            if (giuCuaSo && _mo != null && _mo._doc.Equals(doc))
            {
                var tenCu = _mo._kq.Muc.ToDictionary(m => m.Khoa ?? "", m => m.Ten);
                foreach (var m in kq.Muc)
                    if (m.Khoa != null && tenCu.TryGetValue(m.Khoa, out var ten)) m.Ten = ten;
                _mo._tuyenDangMo = null;
                _mo._tuyenTheoMoHinh = null;
                _mo._tuKhoa.Clear();
                _mo._loc = 0;
                _mo.DatChip();
                _mo.Nap(doc, kq, nut, tc, phamVi, viewId, chon, quetVung);
                _mo._oTrangThai.Text = "Đã bốc khối lượng theo phạm vi mới.";
                return;
            }
            if (_mo != null)
            {
                try { _mo.Close(); }
                catch (InvalidOperationException ex) { NhatKy.Loi("Bốc KL: đóng cửa sổ cũ", ex); }
                _mo = null;
            }
            var w = new CuaSoKL(BangMau.TheoRevit(), tuyChon);
            w.Nap(doc, kq, nut, tc, phamVi, viewId, chon, quetVung);
            new WindowInteropHelper(w).Owner = app.MainWindowHandle;
            // anh 23/11: "bản quá to bấm tích thì bị che hết" → mặc định DẢI DƯỚI màn có Revit (rộng hết, cao 46 %), anh kéo / đổi cỡ thì lần sau
            // mở đúng chỗ đó (kể cả màn thứ hai); nội dung co / giãn theo tỷ lệ chung; bấm dòng zoom phần tử vào phần màn KHÔNG bị cửa sổ che
            ViTriCuaSo.CanGiuaLon(w, (FrameworkElement)w.Content, app.MainWindowHandle, RongThietKe, CaoThietKe, vung => ViTriMo(w, vung));
            w.Closing += (s, e) => LuuViTri(w);
            _mo = w;
            w.Closed += (s, e) => { if (_mo == w) _mo = null; };
            w.Show();
        }

        /// <summary>Cỡ thiết kế (DIP) trước khi co / giãn theo màn hình.</summary>
        internal const double RongThietKe = 1460, CaoThietKe = 940;

        /// <summary>Chỗ + cỡ cửa sổ anh đặt lần trước (cấp người dùng, mọi dự án).</summary>
        internal const string KhoaViTri = "BocKLOngGio.CuaSo";

        /// <summary>Phần cao vùng làm việc của dải dưới mặc định.</summary>
        internal const double PhanCaoDaiDuoi = 0.46;

        /// <summary>Chỗ mở: chỗ anh đặt lần trước nếu còn trên một màn đang cắm; không thì dải dưới màn có Revit.</summary>
        static Rect ViTriMo(Window w, Rect vung)
        {
            var nho = CaiDat.DocCap<ViTriCuaSoKL>(KhoaViTri, null, false, out _, out _);
            if (nho != null && nho.Rong >= 400 && nho.Cao >= 240)
            {
                var r = new Rect(nho.Trai, nho.Tren, nho.Rong, nho.Cao);
                // thanh tiêu đề (dải 40 DIP trên cùng) phải nằm trên một màn đang cắm — màn đã rút thì về mặc định. Còn thì KẸP vào vùng làm việc của màn
                // CHỨA chỗ nhớ (soát 23/11 chiều #6: chỗ nhớ cao hơn vùng / đổi độ phân giải → hàng chân Xuất Excel / Đóng nằm dưới taskbar)
                if (ViTriCuaSo.TrenManHinh(w, new Rect(r.Left + 40, r.Top, Math.Max(10, r.Width - 80), 40))) return ViTriCuaSo.KepVaoManChua(w, r);
            }
            return DaiDuoi(vung);
        }

        internal static Rect DaiDuoi(Rect vung)
        {
            double cao = Math.Min(vung.Height, Math.Max(380, Math.Round(vung.Height * PhanCaoDaiDuoi)));
            return new Rect(vung.Left, vung.Bottom - cao, vung.Width, cao);
        }

        static void LuuViTri(Window w)
        {
            if (w.WindowState != WindowState.Normal || w.ActualWidth < 400 || w.ActualHeight < 240) return;
            try { CaiDat.Luu(KhoaViTri, new ViTriCuaSoKL { Trai = w.Left, Tren = w.Top, Rong = w.ActualWidth, Cao = w.ActualHeight }, null, false); }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidOperationException) { NhatKy.Loi("Bốc KL: nhớ chỗ cửa sổ", ex); }
        }

        /// <summary>Bộ thử: vùng che hiện tại.</summary>
        internal int[] VungCheThu => VungChe();

        /// <summary>Bộ thử: nút Xuất Excel (đo đáy hàng chân so với vùng làm việc).</summary>
        internal Button NutXuatThu => _nutXuat;

        /// <summary>Vùng màn hình (điểm ảnh) cửa sổ đang che — để zoom đặt phần tử ra chỗ không bị che.</summary>
        int[] VungChe()
        {
            if (!IsVisible || WindowState == WindowState.Minimized) return null;
            var src = PresentationSource.FromVisual(this);
            if (src?.CompositionTarget == null) return null;
            var m = src.CompositionTarget.TransformToDevice;
            var a = m.Transform(new Point(Left, Top));
            var b = m.Transform(new Point(Left + ActualWidth, Top + ActualHeight));
            return new[] { (int)Math.Round(a.X), (int)Math.Round(a.Y), (int)Math.Round(b.X), (int)Math.Round(b.Y) };
        }

        CuaSoKL(BangMau m, TuyChonBocKL tuyChon)
        {
            _m = m;
            _tuyChon = tuyChon ?? new TuyChonBocKL();
            Title = "HT2 · " + BocKLOngGio.TenLenh;
            ShowInTaskbar = true;
            ResizeMode = ResizeMode.CanResize;
            GiaoDien.ApDung(this, m);
            var goc = new Grid { Background = m.NenThan };
            goc.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            goc.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            goc.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            goc.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            GiaoDien.KhungMem(this, goc);
            Content = goc;

            // đầu cực quang
            var dau = GiaoDien.DauCucQuang(this, m, BieuTuong.AnhLenh(BocKLOngGio.TenLenh), GiaoDien.KhBang, BocKLOngGio.TenLenh, true, out _, out _oPhu, out _oCamXuc, out _, gon: true);
            goc.Children.Add(dau);

            // thanh lọc + thứ tự nhánh
            var thanh = new DockPanel { Margin = new Thickness(18, 7, 18, 7) };
            Grid.SetRow(thanh, 1);
            _locTatCa = Chip("Tất cả", 0);
            _locKiem = Chip("Cần kiểm", 1);
            _locChuaTick = Chip("Chưa tick", 2);
            var loc = new StackPanel { Orientation = Orientation.Horizontal };
            loc.Children.Add(_locTatCa); loc.Children.Add(_locKiem); loc.Children.Add(_locChuaTick);
            DockPanel.SetDock(loc, Dock.Left);
            thanh.Children.Add(loc);
            var nh = new StackPanel { Orientation = Orientation.Horizontal };
            nh.Children.Add(GiaoDien.Chu("Nhánh cấp 2:", 12.5, m.ChuPhu, xuongDong: false));
            ((TextBlock)nh.Children[0]).Margin = new Thickness(0, 0, 8, 0);
            ((TextBlock)nh.Children[0]).VerticalAlignment = VerticalAlignment.Center;
            _nhLon = Doan("Lớn trước", true);
            _nhDoc = Doan("Dọc trục", false);
            _nhLon.IsChecked = _tuyChon.NhanhLonTruoc;
            _nhDoc.IsChecked = !_tuyChon.NhanhLonTruoc;
            nh.Children.Add(_nhLon); nh.Children.Add(_nhDoc);
            DockPanel.SetDock(nh, Dock.Right);
            thanh.Children.Add(nh);
            var nutPhamVi = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(12, 0, 8, 0) };
            nutPhamVi.Children.Add(NutPhamVi("Cả view", "Bốc các tuyến trong view đang mở", PhamViBocKL.CaView));
            nutPhamVi.Children.Add(NutPhamVi("Chọn tuyến", "Bấm một ống trên mỗi tuyến, rồi bốc mạng nối với các ống đó", PhamViBocKL.ChonTuyen));
            nutPhamVi.Children.Add(NutPhamVi("Quét vùng", "Chỉ bốc các phần tử được chọn bằng khung quét", PhamViBocKL.QuetVung));
            DockPanel.SetDock(nutPhamVi, Dock.Right);
            thanh.Children.Add(nutPhamVi);

            // thân: cây mục bên trái + lưới KL
            var than = new Grid { Margin = new Thickness(18, 0, 18, 0) };
            than.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(274) });
            than.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            than.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetRow(than, 2);
            var tra = new DockPanel { Margin = new Thickness(10) };
            var dauTra = new StackPanel();
            dauTra.Children.Add(GiaoDien.Chu("Tuyến có khối lượng", 14, m.Chu, dam: true));
            _tuKhoa = new TextBox { VerticalContentAlignment = VerticalAlignment.Center, ToolTip = "Ví dụ: SAD, RAD, 129, AHU 1.2.1, 800x350" };
            System.Windows.Automation.AutomationProperties.SetName(_tuKhoa, "Tìm theo tên tuyến, mã hệ hoặc cỡ ống");
            var tim = new Grid();
            tim.Children.Add(_tuKhoa);
            var goiYTim = GiaoDien.Chu("Tên tuyến, hệ, cỡ ống…", 12, m.ChuPhu, xuongDong: false);
            goiYTim.VerticalAlignment = VerticalAlignment.Center;
            goiYTim.Margin = new Thickness(10, 0, 0, 0);
            goiYTim.IsHitTestVisible = false;
            tim.Children.Add(goiYTim);
            _tuKhoa.TextChanged += (s, e) =>
            {
                goiYTim.Visibility = _tuKhoa.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
                _tuyenTheoMoHinh = null;
                DungCay();
            };
            _tuKhoa.KeyDown += (s, e) =>
            {
                if (e.Key != Key.Enter) return;
                e.Handled = true;
                var t = TuyenHien().FirstOrDefault();
                if (t != null) AnToan("mở tuyến", () => MoTuyen(t));
            };
            var tuRevit = NutChucNang("Tìm từ phần chọn Revit", GiaoDien.KhChon);
            tuRevit.Margin = new Thickness(6, 0, 0, 0);
            tuRevit.ToolTip = "Chọn ống hoặc phụ kiện trên bản vẽ, rồi bấm nút này để tới dòng KL của nó";
            tuRevit.Click += (s, e) => AnToan("tìm từ Revit", TimTuRevit);
            var traTren = new DockPanel { Margin = new Thickness(12, 0, 0, 0), MaxWidth = 410, HorizontalAlignment = HorizontalAlignment.Stretch };
            DockPanel.SetDock(tuRevit, Dock.Right);
            traTren.Children.Add(tuRevit);
            traTren.Children.Add(tim);
            thanh.Children.Add(traTren);
            goc.Children.Add(thanh);
            _demTuyen = GiaoDien.Chu("", 11.5, m.ChuPhu, xuongDong: false);
            _demTuyen.Margin = new Thickness(0, 5, 0, 4);
            dauTra.Children.Add(_demTuyen);
            DockPanel.SetDock(dauTra, Dock.Top);
            tra.Children.Add(dauTra);
            _cay = new StackPanel();
            tra.Children.Add(new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = _cay });
            than.Children.Add(GiaoDien.The(m, tra));
            _luoi = TaoLuoi();
            var bang = new DockPanel();
            var dauBang = new DockPanel { Margin = new Thickness(9, 3, 9, 3) };
            _nutVeToanBo = GiaoDien.Nut(this, "Hiện cả bảng", null, "NutNho");
            _nutVeToanBo.Click += (s, e) => AnToan("hiện cả bảng", VeToanBo);
            DockPanel.SetDock(_nutVeToanBo, Dock.Right);
            dauBang.Children.Add(_nutVeToanBo);
            var cotExcelKhac = GiaoDien.Nut(this, "Hiện / ẩn cột ▾", null, "NutNho");
            cotExcelKhac.Margin = new Thickness(0, 0, 8, 0);
            cotExcelKhac.ToolTip = "Các cột của bảng cũng áp dụng khi xuất Excel.";
            cotExcelKhac.Click += (s, e) => MoCotExcel(cotExcelKhac);
            DockPanel.SetDock(cotExcelKhac, Dock.Right);
            dauBang.Children.Add(cotExcelKhac);
            _tieuDeBang = GiaoDien.Chu("", 13, m.Chu, dam: true, xuongDong: false);
            _tieuDeBang.VerticalAlignment = VerticalAlignment.Center;
            _tieuDeBang.TextTrimming = TextTrimming.CharacterEllipsis;
            _dangDoc = new ProgressBar { Width = 104, Height = 7, Minimum = 0, Maximum = 100, VerticalAlignment = VerticalAlignment.Center, Foreground = m.NhanMau };
            _phanTram = GiaoDien.Chu("", 12, m.Chu, dam: true, xuongDong: false);
            _phanTram.TextAlignment = TextAlignment.Right;
            _phanTram.MinWidth = 36;
            _phanTram.Margin = new Thickness(6, 0, 0, 0);
            _phanTram.VerticalAlignment = VerticalAlignment.Center;
            _tienTrinh = new StackPanel { Orientation = Orientation.Horizontal, Visibility = Visibility.Collapsed, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
            _tienTrinh.Children.Add(_dangDoc);
            _tienTrinh.Children.Add(_phanTram);
            DockPanel.SetDock(_tienTrinh, Dock.Right);
            dauBang.Children.Add(_tienTrinh);
            dauBang.Children.Add(_tieuDeBang);
            DockPanel.SetDock(dauBang, Dock.Top);
            bang.Children.Add(dauBang);
            bang.Children.Add(_luoi);
            var theLuoi = GiaoDien.The(m, bang, new Thickness(2));
            Grid.SetColumn(theLuoi, 2);
            than.Children.Add(theLuoi);
            goc.Children.Add(than);

            // chân: trạng thái + tên sheet + nút
            var chan = new DockPanel { Margin = new Thickness(18, 10, 18, 14), LastChildFill = true };
            Grid.SetRow(chan, 3);
            var nut = new StackPanel { Orientation = Orientation.Horizontal };
            DockPanel.SetDock(nut, Dock.Right);
            nut.Children.Add(GiaoDien.Chu("Tên sheet", 12.5, m.ChuPhu, xuongDong: false));
            ((TextBlock)nut.Children[0]).VerticalAlignment = VerticalAlignment.Center;
            ((TextBlock)nut.Children[0]).Margin = new Thickness(0, 0, 8, 0);
            _oSheet = new TextBox { Width = 170, VerticalContentAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
            nut.Children.Add(_oSheet);

            _nutLamMoi = GiaoDien.Nut(this, "Làm mới", GiaoDien.KhLamMoi, "NutPhu");
            _nutLamMoi.Margin = new Thickness(0, 0, 8, 0);
            _nutLamMoi.Click += (s, e) => LamMoi();
            nut.Children.Add(_nutLamMoi);
            _nutXuat = GiaoDien.Nut(this, "Xuất Excel", GiaoDien.KhLuu, "NutRuc");
            _nutXuat.Margin = new Thickness(0, 0, 8, 0);
            _nutXuat.ToolTip = "Xuất toàn bộ phạm vi đang bốc. Bộ lọc tìm tuyến chỉ dùng để tra bảng.";
            _nutXuat.Click += (s, e) => Xuat();
            nut.Children.Add(_nutXuat);
            if (!string.IsNullOrWhiteSpace(_tuyChon.TepExcelCaNhan))
            {
                _nutThemSheet = GiaoDien.Nut(this, "Thêm sheet vào file", null, "NutPhu");
                _nutThemSheet.Margin = new Thickness(0, 0, 8, 0);
                _nutThemSheet.ToolTip = "Chọn workbook nhận sheet mới, dùng quy tắc của chính workbook đó.";
                _nutThemSheet.Click += (s, e) => Xuat(themSheet: true);
                nut.Children.Add(_nutThemSheet);
            }
            var dong = GiaoDien.Nut(this, "Đóng", null, "NutPhu");
            dong.Click += (s, e) => Close();
            nut.Children.Add(dong);
            chan.Children.Add(nut);
            _oTrangThai = GiaoDien.Chu("", 12.5, m.ChuPhu);
            _oTrangThai.VerticalAlignment = VerticalAlignment.Center;
            chan.Children.Add(_oTrangThai);
            goc.Children.Add(chan);

            PreviewKeyDown += (s, e) => { if (e.Key == Key.Escape && !_dangXuat) Close(); };
        }

        // ---------------- dữ liệu ----------------

        void Nap(RvDoc doc, KetQuaKL kq, List<NutKL> nut, TuyChonKL tc, string phamVi, RvId viewId, List<long> chon, bool quetVung)
        {
            foreach (var h in _hang) _tick[h.Khoa] = h.DaKiem;
            _doc = doc;
            _kq = kq;
            _coKetQua = kq.Muc.Count > 0;
            _nut = nut;
            _tc = tc;
            _phamVi = phamVi;
            _viewId = viewId;
            _chon = chon ?? new List<long>();
            _quetVung = quetVung;
            var khoaTuyen = _tuyenDangMo?.Muc.Khoa;
            _tuyen = TuyenTraKL.Lap(kq.Muc, nut);
            _tuyenDangMo = khoaTuyen == null ? null : _tuyen.FirstOrDefault(t => t.Muc.Khoa == khoaTuyen);
            _tuyenTheoMoHinh = null;
            _hang.Clear();
            var moiGhep = BangMoiGhepExcel.Doc(TepMauXuat());
            var mauKhoi = new[] { 0xF5A15B, 0xF06FA0, 0xA27BF0, 0x4CC3A5, 0x5AA9F0, 0xE6B23C, 0xD97AD9, 0x7CB86B };
            foreach (var muc in kq.Muc)
            {
                _hang.Add(new HangKL { Muc = muc });
                foreach (var d in muc.Dong)
                {
                    var h = new HangKL
                    {
                        Muc = muc, Dong = d, KieuMoiGhep = moiGhep.Tinh(d),
                        MauKhoi = d.Gom ? _m.ChuMo : d.Khoi == 0 ? BangMau.Co(_m.CNhanMau) : BangMau.Co(BangMau.Mau(mauKhoi[(d.Khoi - 1) % mauKhoi.Length])),
                    };
                    if (_tick.TryGetValue(h.Khoa, out bool t)) h.DaKiem = t;
                    h.PropertyChanged += (s, e) => { if (e.PropertyName == nameof(HangKL.DaKiem)) CapNhatDem(); };
                    _hang.Add(h);
                }
            }
            if (_xem == null)
            {
                _xem = CollectionViewSource.GetDefaultView(_hang);
                _xem.Filter = o => Loc((HangKL)o);
                _luoi.ItemsSource = _xem;
            }
            else LamTuoi();
            if (_coKetQua && string.IsNullOrWhiteSpace(_oSheet.Text)) _oSheet.Text = XuatExcelKL.TenSheet(TenSheetMacDinh(phamVi));
            _nutLamMoi.IsEnabled = _coKetQua;
            DatNutXuat(_coKetQua && !_dangXuat && !_dangDoiPhamVi);
            _oPhu.Text = phamVi;
            CapNhatTieuDeBang();
            DungCay();
            CapNhatDem();
        }

        static string TenSheetMacDinh(string phamVi)
        {
            var s = phamVi ?? "KL";
            int a = s.IndexOf('"'), b = s.LastIndexOf('"');
            return "KL_" + (a >= 0 && b > a ? s.Substring(a + 1, b - a - 1) : "ong gio");
        }

        bool Loc(HangKL h)
        {
            if (_tuyenDangMo != null && h.Muc != _tuyenDangMo.Muc) return false;
            if (_loc == 0 || h.LaTieuDe) return true;
            if (_loc == 1) return h.CanKiem;
            return !h.DaKiem;
        }

        void CapNhatDem()
        {
            int soDong = _hang.Count(h => !h.LaTieuDe), soKiem = _hang.Count(h => h.CanKiem), soTick = _hang.Count(h => !h.LaTieuDe && h.DaKiem);
            _oCamXuc.Text = !_coKetQua ? "Chọn Cả view, Chọn tuyến hoặc Quét vùng trên thanh trên." : _kq.Muc.Count + " mục · " + soDong + " dòng" + (soKiem > 0 ? " · " + soKiem + " dòng cần kiểm" : " · không dòng nào cần kiểm") + " · đã tick " + soTick + "/" + soDong;
            _locKiem.Content = "Cần kiểm (" + soKiem + ")";
            _locChuaTick.Content = "Chưa tick (" + (soDong - soTick) + ")";
            // lọc "Chưa tick": lọc lại SAU khi ô tick cập nhật xong (không Refresh giữa lúc binding đang ghi)
            if (_loc == 2) Dispatcher.BeginInvoke(new Action(LamTuoi), System.Windows.Threading.DispatcherPriority.Background);
        }

        /// <summary>
        /// Lọc lại danh sách AN TOÀN: kết thúc ô đang sửa trước — Refresh giữa lúc DataGrid đang EditItem ném InvalidOperationException trên
        /// luồng chính Revit (soát 23/11: bấm lệch ô tick rồi bấm chip lọc → có thể văng Revit).
        /// </summary>
        void LamTuoi()
        {
            if (_xem == null) return;
            try
            {
                _luoi?.CommitEdit(DataGridEditingUnit.Row, true);
                _xem.Refresh();
            }
            catch (InvalidOperationException ex) { NhatKy.Loi("Bốc KL: lọc lại danh sách", ex); }
        }

        // ---------------- cây mục ----------------

        IEnumerable<TuyenTraKL> TuyenHien()
            => _tuyen.Where(t => (_tuyenTheoMoHinh == null || _tuyenTheoMoHinh.Contains(t)) && t.Khop(_tuKhoa.Text));

        void DungCay()
        {
            _cay.Children.Clear();
            var hitt = TuyenHien().ToList();
            _demTuyen.Text = hitt.Count + "/" + _tuyen.Count + " tuyến" + (_tuyenTheoMoHinh != null ? " khớp phần chọn Revit" : "");
            if (hitt.Count == 0)
            {
                _cay.Children.Add(GiaoDien.Chu(_coKetQua ? "Không tìm thấy tuyến." : "Danh sách tuyến sẽ hiện sau khi bốc.", 12, _m.ChuPhu));
                return;
            }
            foreach (var tuy in hitt)
            {
                var muc = tuy.Muc;
                bool dangMo = tuy == _tuyenDangMo;
                var the = new Border
                {
                    Background = dangMo ? _m.ChonMem : _m.MatThe,
                    BorderBrush = dangMo ? _m.NhanMau : _m.VienMem,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(8),
                    Margin = new Thickness(0, 0, 0, 6),
                    Padding = new Thickness(6, 4, 6, 4),
                };
                var cau = new StackPanel();
                var b = GiaoDien.Nut(this, tuy.TieuDe, null, "NutNho");
                b.HorizontalAlignment = HorizontalAlignment.Stretch;
                b.HorizontalContentAlignment = HorizontalAlignment.Left;
                b.ToolTip = "Hiện các dòng khối lượng của tuyến này";
                b.Click += (s, e) => AnToan("mở tuyến", () => MoTuyen(tuy));
                cau.Children.Add(b);
                var chiTiet = GiaoDien.Chu(tuy.ChiTiet, 11.5, _m.ChuPhu);
                chiTiet.Margin = new Thickness(6, 1, 4, 3);
                cau.Children.Add(chiTiet);
                if (dangMo)
                {
                    var xem = GiaoDien.Nut(this, "Xem tuyến trong Revit", GiaoDien.KhChon, "NutNho");
                    xem.Click += (s, e) => AnToan("xem tuyến trong Revit", () => Chon(
                        muc.IdTuyen.Concat(muc.Dong.SelectMany(d => d.Ids)).Distinct().ToList()));
                    cau.Children.Add(xem);
                    foreach (var k in muc.Khoi)
                    {
                        int dem = Math.Max(0, k.DongCuoi - k.DongDau + 1);
                        var nh = GiaoDien.Nut(this, (k.Cap == 1 ? "Trục chính" : k.Ten) + " · " + dem + " dòng", null, "NutNho");
                        nh.HorizontalAlignment = HorizontalAlignment.Stretch;
                        nh.HorizontalContentAlignment = HorizontalAlignment.Left;
                        nh.Margin = new Thickness(k.Cap == 1 ? 0 : 8, 2, 0, 2);
                        nh.Click += (s, e) => AnToan("tới nhánh", () => TroiToiKhoi(muc, k));
                        cau.Children.Add(nh);
                    }
                    int gom = muc.Dong.Count(d => d.Gom);
                    if (gom > 0)
                    {
                        var denGom = GiaoDien.Nut(this, "Gom cuối mục · " + gom + " dòng", null, "NutNho");
                        denGom.HorizontalAlignment = HorizontalAlignment.Stretch;
                        denGom.Click += (s, e) => AnToan("tới dòng gom", () => MoTuyen(tuy, muc.Dong.First(d => d.Gom)));
                        cau.Children.Add(denGom);
                    }
                    var sua = new Expander { Header = "Đổi tên mục Excel", Margin = new Thickness(4, 5, 0, 2), Foreground = _m.ChuPhu };
                    var oTen = new TextBox { Text = muc.Ten, Margin = new Thickness(0, 4, 0, 1) };
                    oTen.TextChanged += (s, e) =>
                    {
                        if (_dangXuat || string.IsNullOrWhiteSpace(oTen.Text)) return;
                        muc.Ten = oTen.Text;
                        b.Content = tuy.TieuDe;
                        chiTiet.Text = tuy.ChiTiet;
                        CapNhatTieuDeBang();
                        foreach (var h in _hang.Where(x => x.LaTieuDe && x.Muc == muc)) h.Bao(nameof(HangKL.MoTa));
                    };
                    sua.Content = oTen;
                    cau.Children.Add(sua);
                }
                the.Child = cau;
                _cay.Children.Add(the);
            }
        }

        void CapNhatTieuDeBang()
        {
            _tieuDeBang.Text = !_coKetQua ? "Chưa bốc khối lượng" : _tuyenDangMo == null ? "Toàn bộ bảng khối lượng" : _tuyenDangMo.TieuDe + " · " + _tuyenDangMo.Muc.Dong.Count + " dòng";
            _nutVeToanBo.Visibility = _tuyenDangMo == null ? Visibility.Collapsed : Visibility.Visible;
        }

        void MoTuyen(TuyenTraKL tuy, DongKL dong = null)
        {
            var cu = _tuyenDangMo;
            _tuyenDangMo = tuy;
            _loc = 0;
            DatChip();
            LamTuoi();
            CapNhatTieuDeBang();
            if (cu != tuy) DungCay();
            var hang = _hang.FirstOrDefault(h => h.Muc == tuy.Muc && h.Dong == dong);
            if (hang == null) return;
            _diToiDong = true;
            try
            {
                _luoi.SelectedItem = hang;
                _luoi.ScrollIntoView(hang);
            }
            finally { _diToiDong = false; }
        }

        void VeToanBo()
        {
            var cu = _tuyenDangMo;
            _tuyenDangMo = null;
            _tuyenTheoMoHinh = null;
            _tuKhoa.Clear();
            _loc = 0;
            DatChip();
            LamTuoi();
            CapNhatTieuDeBang();
            DungCay();
            var hang = _hang.FirstOrDefault(h => h.Muc == cu?.Muc && h.LaTieuDe);
            if (hang != null) _luoi.ScrollIntoView(hang);
        }

        void TroiToiKhoi(MucKL muc, KhoiKL k)
        {
            if (k.DongDau < 0 || k.DongDau >= muc.Dong.Count) return;
            MoTuyen(_tuyenDangMo, muc.Dong[k.DongDau]);
            var ids = muc.Dong.Skip(k.DongDau).Take(k.DongCuoi - k.DongDau + 1).SelectMany(d => d.Ids).Distinct().ToList();
            Chon(ids);
        }

        void TimTuRevit()
        {
            if (!ViecRevitKL.Yeu(app => AnToan("tìm từ Revit", () =>
            {
                if (_mo != this) return;
                var ui = app.ActiveUIDocument;
                if (ui == null || !ui.Document.Equals(_doc))
                {
                    _oTrangThai.Text = "Chuyển sang đúng mô hình của bảng KL.";
                    return;
                }
                var idChon = ui.Selection.GetElementIds();
                if (idChon.Count == 0)
                {
                    _oTrangThai.Text = "Chọn ống hoặc phụ kiện trên bản vẽ Revit, rồi bấm Tìm từ phần chọn Revit.";
                    return;
                }
                var trucTiep = new HashSet<long>(idChon.Select(Compat.Id));
                var ids = new HashSet<long>(trucTiep);
                var thay = _tuyen.Where(t => t.PhanTu.Overlaps(trucTiep)).ToList();
                if (thay.Count == 0)
                {
                    ids.UnionWith(BocKLOngGio.HatGiong(_doc, idChon).Select(e => Compat.Id(e.Id)));
                    thay = _tuyen.Where(t => t.PhanTu.Overlaps(ids)).ToList();
                }
                if (thay.Count == 0)
                {
                    _oTrangThai.Text = "Phần chọn chưa có trong bảng hiện tại. Dùng Chọn tuyến hoặc Quét vùng để bốc.";
                    return;
                }
                _tuKhoa.Clear();
                _tuyenTheoMoHinh = new HashSet<TuyenTraKL>(thay);
                if (thay.Count == 1)
                {
                    var tuy = thay[0];
                    var dong = tuy.Muc.Dong.FirstOrDefault(d => d.Ids.Any(trucTiep.Contains))
                        ?? tuy.Muc.Dong.FirstOrDefault(d => d.Ids.Any(ids.Contains));
                    MoTuyen(tuy, dong);
                    _oTrangThai.Text = tuy.TieuDe + (dong == null ? " · phần tử thuộc tuyến, không có dòng riêng" : " · STT " + dong.Stt);
                }
                else
                {
                    _tuyenDangMo = null;
                    LamTuoi();
                    CapNhatTieuDeBang();
                    _oTrangThai.Text = "Phần chọn khớp " + thay.Count + " tuyến. Chọn tuyến ở danh sách bên trái.";
                }
                DungCay();
            }))) _oTrangThai.Text = "Revit đang xử lý yêu cầu. Bấm lại khi Revit rảnh.";
        }

        Button NutChucNang(string nhan, string bieuTuong = null)
        {
            var b = GiaoDien.Nut(this, nhan, bieuTuong, "NutPhu");
            b.Background = BangMau.Co(BangMau.Mau(_m.Toi ? 0x36304A : 0xF1E9FC));
            b.BorderBrush = BangMau.Co(_m.CNhanMau);
            b.FontWeight = FontWeights.SemiBold;
            return b;
        }

        void MoCotExcel(Button b)
        {
            var an = XuatExcelKL.DocCotAn(_tuyChon.CotExcelAn);
            var menu = new ContextMenu { PlacementTarget = b, Placement = PlacementMode.Bottom, MaxHeight = 510 };
            foreach (bool trenBang in new[] { true, false })
            {
                if (!trenBang) menu.Items.Add(new Separator());
                menu.Items.Add(new MenuItem { Header = trenBang ? "Bảng KL và Excel" : "Chỉ trong Excel", IsEnabled = false });
                foreach (var c in XuatExcelKL.CotHienThi.Where(c => _cotBang.ContainsKey(c.Cot) == trenBang))
                {
                    var item = new MenuItem { Header = c.Nhan, Tag = c.Cot, IsCheckable = true, IsChecked = !an.Contains(c.Cot), StaysOpenOnClick = true };
                    item.Click += (s, e) => DatHienCotExcel(c.Cot, item.IsChecked);
                    menu.Items.Add(item);
                }
            }
            b.ContextMenu = menu;
            menu.IsOpen = true;
        }

        void DatHienCotExcel(string cot, bool hien)
        {
            var an = XuatExcelKL.DocCotAn(_tuyChon.CotExcelAn);
            if (hien) an.Remove(cot); else an.Add(cot);
            if (_cotBang.TryGetValue(cot, out var c))
                c.Visibility = hien ? Visibility.Visible : Visibility.Collapsed;
            _tuyChon.CotExcelAn = string.Join(",", XuatExcelKL.CotHienThi.Where(x => an.Contains(x.Cot)).Select(x => x.Cot));
            LuuTuyChon();
        }

        Button NutPhamVi(string nhan, string goiY, PhamViBocKL phamVi)
        {
            var b = NutChucNang(nhan);
            b.Margin = new Thickness(0, 0, 4, 0);
            b.ToolTip = goiY;
            b.Click += (s, e) => AnToan("đổi phạm vi", () => DoiPhamVi(phamVi));
            return b;
        }

        void DoiPhamVi(PhamViBocKL phamVi)
        {
            if (_dangDoiPhamVi || _dangXuat) return;
            _dangDoiPhamVi = true;
            HienDangDoc(5, phamVi == PhamViBocKL.CaView ? "Đang bốc cả view…" :
                phamVi == PhamViBocKL.ChonTuyen ? "Đang mở chế độ chọn tuyến…" : "Đang mở chế độ quét vùng…");
            // Đẩy yêu cầu sang Revit ngay trong sự kiện bấm, sau khi đã đặt trạng thái tiến trình.
            if (!ViecRevitKL.Yeu(app => AnToan("bốc theo phạm vi", () =>
            {
                bool xong = false;
                try
                {
                    if (_mo != this) return;
                    if (app.ActiveUIDocument == null || !app.ActiveUIDocument.Document.Equals(_doc))
                    {
                        _oTrangThai.Text = "Chuyển sang đúng mô hình của bảng KL.";
                        return;
                    }
                    if (phamVi != PhamViBocKL.CaView) Hide();
                    var bao = BocKLOngGio.ChayPhamVi(app, phamVi, () =>
                    {
                        if (_mo != this) return;
                        if (!IsVisible) Show();
                    }, (phanTram, nhan) => HienDangDoc(phanTram, nhan, veNgay: true));
                    xong = string.IsNullOrEmpty(bao);
                    _oTrangThai.Text = xong ? "Đã bốc khối lượng theo phạm vi mới." : bao;
                }
                finally
                {
                    if (_mo == this && !IsVisible) Show();
                    DongDangDoc(xong);
                }
            })))
            {
                _oTrangThai.Text = "Revit đang xử lý yêu cầu. Bấm lại khi Revit rảnh.";
                DongDangDoc();
            }
        }

        void CapNhatTienTrinh(int phanTram, string nhan)
        {
            _tienTrinh.Visibility = Visibility.Visible;
            _dangDoc.Value = phanTram;
            _phanTram.Text = phanTram.ToString(CultureInfo.InvariantCulture) + "%";
            _tieuDeBang.Text = nhan;
            _oTrangThai.Text = nhan;
        }

        void HienDangDoc(int phanTram, string nhan, bool veNgay = false)
        {
            CapNhatTienTrinh(phanTram, nhan);
            _nutLamMoi.IsEnabled = false;
            DatNutXuat(false);
            if (veNgay && IsVisible)
                Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Loaded, new Action(() => { }));
        }

        void KetThucTienTrinh(bool xong)
        {
            if (xong)
            {
                _dangDoc.Value = 100;
                _phanTram.Text = "100%";
            }
            else
            {
                _tienTrinh.Visibility = Visibility.Collapsed;
            }
            CapNhatTieuDeBang();
            _nutLamMoi.IsEnabled = _coKetQua && !_dangXuat && !_dangDoiPhamVi;
            DatNutXuat(_nutLamMoi.IsEnabled);
        }

        void DongDangDoc(bool xong = false)
        {
            _dangDoiPhamVi = false;
            KetThucTienTrinh(xong);
        }

        // ---------------- lưới ----------------

        DataGrid TaoLuoi()
        {
            var vienCot = _m.VienMem.Clone();
            vienCot.Opacity = 0.55;
            var g = new DataGrid
            {
                AutoGenerateColumns = false, CanUserAddRows = false, CanUserDeleteRows = false, CanUserReorderColumns = false, CanUserSortColumns = false,
                HeadersVisibility = DataGridHeadersVisibility.Column, SelectionMode = DataGridSelectionMode.Single, SelectionUnit = DataGridSelectionUnit.FullRow,
                GridLinesVisibility = DataGridGridLinesVisibility.All, HorizontalGridLinesBrush = _m.VienMem, VerticalGridLinesBrush = vienCot, Background = _m.MatThe, BorderThickness = new Thickness(0),
                // CHỈ ĐỌC: ô tick là CheckBox trong CellTemplate (bấm được) — lưới không bao giờ vào chế độ sửa (EditItem chặn Refresh khi lọc)
                EnableRowVirtualization = true, EnableColumnVirtualization = true, RowHeaderWidth = 0, IsReadOnly = true, FontSize = 12.5,
            };
            VirtualizingPanel.SetVirtualizationMode(g, VirtualizationMode.Recycling);
            if (TryFindResource("TieuDeCot") is Style tdc)
            {
                var dauCot = new Style(typeof(DataGridColumnHeader), tdc);
                dauCot.Setters.Add(new Setter(BorderBrushProperty, vienCot));
                dauCot.Setters.Add(new Setter(BorderThicknessProperty, new Thickness(0, 0, 1, 1)));
                g.ColumnHeaderStyle = dauCot;
            }
            if (TryFindResource("OLuoi") is Style ol) g.CellStyle = ol;
            var kieuHang = new Style(typeof(DataGridRow), TryFindResource("HangLuoi") as Style);
            var tdNen = _m.Toi ? BangMau.Co(BangMau.Mau(0x4A4420)) : BangMau.Co(BangMau.Mau(0xFFF6B8));
            var tdChu = _m.Toi ? BangMau.Co(BangMau.Mau(0xFF9C8F)) : BangMau.Co(BangMau.Mau(0xC00000));
            var kiemNen = _m.Toi ? BangMau.Co(BangMau.Mau(0x55283A)) : BangMau.Co(BangMau.Mau(0xFFC7CE));
            var t1 = new DataTrigger { Binding = new Binding(nameof(HangKL.LaTieuDe)), Value = true };
            t1.Setters.Add(new Setter(BackgroundProperty, tdNen));
            t1.Setters.Add(new Setter(ForegroundProperty, tdChu));
            t1.Setters.Add(new Setter(FontWeightProperty, FontWeights.Bold));
            var t2 = new DataTrigger { Binding = new Binding(nameof(HangKL.CanKiem)), Value = true };
            t2.Setters.Add(new Setter(BackgroundProperty, kiemNen));
            kieuHang.Triggers.Add(t2);
            kieuHang.Triggers.Add(t1);
            g.RowStyle = kieuHang;

            // dải màu khối (trục cam, mỗi nhánh cấp 2 một màu)
            var dai = new FrameworkElementFactory(typeof(Border));
            dai.SetValue(WidthProperty, 5.0);
            dai.SetValue(Border.CornerRadiusProperty, new CornerRadius(2));
            dai.SetValue(MarginProperty, new Thickness(2, 3, 2, 3));
            dai.SetBinding(Border.BackgroundProperty, new Binding(nameof(HangKL.MauKhoi)));
            g.Columns.Add(new DataGridTemplateColumn { Header = "", Width = 10, CellTemplate = new DataTemplate { VisualTree = dai }, IsReadOnly = true });
            // tick đã kiểm (bấm 1 lần)
            var tick = new FrameworkElementFactory(typeof(CheckBox));
            tick.SetBinding(ToggleButton.IsCheckedProperty, new Binding(nameof(HangKL.DaKiem)) { Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });
            tick.SetBinding(VisibilityProperty, new Binding(nameof(HangKL.LaTieuDe)) { Converter = new KhiSaiThiHien() });
            tick.SetValue(HorizontalAlignmentProperty, HorizontalAlignment.Center);
            tick.SetValue(VerticalAlignmentProperty, VerticalAlignment.Center);
            g.Columns.Add(new DataGridTemplateColumn { Header = "✓", Width = 34, CellTemplate = new DataTemplate { VisualTree = tick }, IsReadOnly = true });
            Cot(g, "STT", nameof(HangKL.Stt), 44, "A");
            Cot(g, "Mã", nameof(HangKL.Ma), 42, "B");
            Cot(g, "Diễn giải", nameof(HangKL.MoTa), 300, "C", xuongDong: true);
            foreach (var c in new[] { ("W", "D"), ("H", "E"), ("W'", "F"), ("H'", "G"), ("W''", "H"), ("H''", "I"), ("L", "J"), ("R/Ø", "K"), ("E/góc", "L") })
                Cot(g, c.Item1, c.Item2, 54, c.Item2);
            Cot(g, "SL", nameof(HangKL.N), 40, "N");
            Cot(g, "Lớp bọc", nameof(HangKL.R), 110, "R");
            Cot(g, "Kiểu mối ghép", nameof(HangKL.KieuMoiGhep), 120, "Q", goiY: "Theo bảng ĐK BỐC KL của mẫu Excel.");
            Cot(g, "Kiểu lệch", nameof(HangKL.T), 150, "T");
            Cot(g, "Ghi chú / Cần kiểm", nameof(HangKL.GhiChu), 360, "S", xuongDong: true);
            g.SelectionChanged += (s, e) =>
            {
                if (!_diToiDong && g.SelectedItem is HangKL h)
                {
                    if (h.Dong != null) Chon(h.Dong.Ids);
                    else Chon(h.Muc.IdTuyen.Concat(h.Muc.Dong.SelectMany(d => d.Ids)).Distinct().ToList());
                }
            };
            return g;
        }

        void Cot(DataGrid g, string tieuDe, string thuocTinh, double rong, string cotExcel, bool xuongDong = false, string goiY = null)
        {
            var c = new DataGridTextColumn
            {
                Header = new TextBlock { Text = tieuDe, ToolTip = goiY },
                Binding = new Binding(thuocTinh) { Mode = BindingMode.OneWay },
                Width = rong,
                IsReadOnly = true,
                Visibility = XuatExcelKL.DocCotAn(_tuyChon.CotExcelAn).Contains(cotExcel) ? Visibility.Collapsed : Visibility.Visible,
            };
            _cotBang.Add(cotExcel, c);
            if (xuongDong)
            {
                var k = new Style(typeof(TextBlock));
                k.Setters.Add(new Setter(TextBlock.TextWrappingProperty, TextWrapping.Wrap));
                k.Setters.Add(new Setter(VerticalAlignmentProperty, VerticalAlignment.Center));
                c.ElementStyle = k;
            }
            else
            {
                var k = new Style(typeof(TextBlock));
                k.Setters.Add(new Setter(VerticalAlignmentProperty, VerticalAlignment.Center));
                k.Setters.Add(new Setter(TextBlock.TextAlignmentProperty, TextAlignment.Center));
                c.ElementStyle = k;
            }
            g.Columns.Add(c);
        }

        sealed class KhiSaiThiHien : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value is bool b && b ? Visibility.Collapsed : Visibility.Visible;
            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
        }

        ToggleButton Chip(string chu, int loc)
        {
            var t = new RadioButton { GroupName = "locKL", Content = chu, Margin = new Thickness(0, 0, 8, 0), Padding = new Thickness(12, 4, 12, 4), IsChecked = loc == 0 };
            if (TryFindResource("Loc") is Style s) t.Style = s;
            t.Click += (o, e) =>
            {
                _loc = loc;
                DatChip();
                LamTuoi();
            };
            return t;
        }

        /// <summary>Handler giao diện chạy trên luồng chính Revit: lỗi ghi nhật ký + thanh trạng thái, không lọt ra Revit.</summary>
        void AnToan(string viec, Action lam)
        {
            try { lam(); }
            catch (Exception ex) when (!(ex is OutOfMemoryException))
            {
                NhatKy.Loi("Bốc KL: " + viec, ex);
                _oTrangThai.Text = "Lỗi khi " + viec + ": " + ex.Message;
            }
        }

        void DatChip()
        {
            _locTatCa.IsChecked = _loc == 0;
            _locKiem.IsChecked = _loc == 1;
            _locChuaTick.IsChecked = _loc == 2;
        }

        ToggleButton Doan(string chu, bool lonTruoc)
        {
            var t = new RadioButton { GroupName = "thuTuKL", Content = chu, Padding = new Thickness(12, 4, 12, 4) };
            if (TryFindResource("Doan") is Style s) t.Style = s;
            t.Click += (o, e) => AnToan("đổi thứ tự nhánh", () => DoiThuTu(lonTruoc));
            return t;
        }

        /// <summary>Đổi thứ tự khối nhánh: chạy lại lõi xếp trên mạng đã đọc (không cần Revit), giữ tick, nhớ lựa chọn.</summary>
        void DoiThuTu(bool lonTruoc)
        {
            if (_dangDoiPhamVi || _dangXuat)
            {
                _nhLon.IsChecked = _tc.NhanhLonTruoc;
                _nhDoc.IsChecked = !_tc.NhanhLonTruoc;
                return;
            }
            _nhLon.IsChecked = lonTruoc;
            _nhDoc.IsChecked = !lonTruoc;
            if (_tc.NhanhLonTruoc == lonTruoc) return;
            _dangDoiPhamVi = true;
            bool xong = false;
            try
            {
                HienDangDoc(15, "Đang xếp lại thứ tự nhánh…", veNgay: true);
                _tc.NhanhLonTruoc = lonTruoc;
                _tuyChon.NhanhLonTruoc = lonTruoc;
                LuuTuyChon();
                var ten = _kq.Muc.ToDictionary(x => x.Khoa ?? "", x => x.Ten);
                var kq = XepKL.Chay(_nut, _tc);
                foreach (var x in kq.Muc) if (x.Khoa != null && ten.TryGetValue(x.Khoa, out var t)) x.Ten = t;
                HienDangDoc(92, "Đang cập nhật thứ tự nhánh…");
                Nap(_doc, kq, _nut, _tc, _phamVi, _viewId, _chon, _quetVung);
                _oTrangThai.Text = lonTruoc ? "Đã xếp nhánh lớn trước." : "Đã xếp theo thứ tự dọc trục.";
                xong = true;
            }
            finally { DongDangDoc(xong); }
        }

        void LuuTuyChon()
        {
            try { CaiDat.Luu(BocKLOngGio.KhoaTuyChon, _tuyChon, _doc, false); }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidOperationException) { NhatKy.Loi("Bốc KL: lưu tuỳ chọn", ex); }
        }

        /// <summary>
        /// Phần chọn Revit do CỬA SỔ này đặt (bấm dòng / khối / mục) — lệnh chạy lại mà phần chọn vẫn y nguyên tập này thì coi như KHÔNG chọn
        /// (bốc lại cả view như lần trước), không thu hẹp lặng lẽ về một mạng (soát 23/11).
        /// </summary>
        static HashSet<long> ChonBoiCuaSo;
        static RvDoc _docChonBoiCuaSo;

        internal static bool LaPhanChonDanhSach(RvDoc doc, IEnumerable<long> ids)
            => ChonBoiCuaSo != null && doc.Equals(_docChonBoiCuaSo) && ChonBoiCuaSo.SetEquals(ids);

        void Chon(List<long> ids)
        {
            if (ids == null || ids.Count == 0) return;
            ChonBoiCuaSo = new HashSet<long>(ids);
            _docChonBoiCuaSo = _doc;
            ChonPhanTu.Yeu(_doc, ids, bao => Dispatcher.BeginInvoke(new Action(() => _oTrangThai.Text = bao)), VungChe());
        }

        // ---------------- làm mới ----------------

        void LamMoi()
        {
            if (_dangDoiPhamVi || _dangXuat) return;
            _dangDoiPhamVi = true;
            HienDangDoc(5, "Đang đọc lại mô hình…");
            var ten = _kq.Muc.ToDictionary(x => x.Khoa ?? "", x => x.Ten);
            bool nhan = ViecRevitKL.Yeu(app =>
            {
                bool xong = false;
                try
                {
                    var doc = app.ActiveUIDocument?.Document;
                    if (doc == null || !doc.Equals(_doc)) { _oTrangThai.Text = "Dự án đang mở không phải dự án của danh sách này — mở lại lệnh."; return; }
                    HienDangDoc(25, "Đang đọc mạng ống gió…", veNgay: true);
                    List<NutKL> nut;
                    if (_viewId != null)
                    {
                        var view = doc.GetElement(_viewId) as Autodesk.Revit.DB.View;
                        if (view == null) { _oTrangThai.Text = "View của danh sách không còn — mở lại lệnh."; return; }
                        nut = BocKLOngGio.DocCaView(doc, view);
                    }
                    else
                    {
                        var chon = _chon.Select(i => doc.GetElement(Compat.Id(i))).Where(e => e != null).ToList();
                        nut = _quetVung ? BocKLOngGio.DocVungChon(doc, chon) : DocMangKL.Doc(doc, chon, null);
                    }
                    var tc = BocKLOngGio.TuyChon(doc, out _);
                    tc.NhanhLonTruoc = _tc.NhanhLonTruoc;
                    HienDangDoc(70, "Đang tính lại khối lượng…", veNgay: true);
                    var kq = XepKL.Chay(nut, tc);
                    foreach (var x in kq.Muc) if (x.Khoa != null && ten.TryGetValue(x.Khoa, out var t)) x.Ten = t;
                    HienDangDoc(92, "Đang cập nhật bảng khối lượng…");
                    Nap(doc, kq, nut, tc, _phamVi, _viewId, _chon, _quetVung);
                    xong = true;
                    _oTrangThai.Text = "Đã đọc lại theo mô hình lúc " + DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture) + " (giữ dấu tick các dòng không đổi).";
                }
                catch (Exception ex) when (!(ex is OutOfMemoryException))
                {
                    NhatKy.Loi("Bốc KL: làm mới", ex);
                    _oTrangThai.Text = "Không đọc lại được: " + ex.Message;
                }
                finally { DongDangDoc(xong); }
            });
            if (!nhan) { DongDangDoc(); _oTrangThai.Text = "Revit chưa nhận yêu cầu — bấm lại khi Revit rảnh."; }
        }

        // ---------------- xuất Excel ----------------

        void Xuat(bool themSheet = false)
        {
            if (_dangXuat || _dangDoiPhamVi || !_coKetQua) return;
            CapNhatTienTrinh(0, themSheet ? "Chọn workbook để thêm sheet…" : "Chọn nơi lưu Excel…");
            try { if (themSheet) ChonTepThemSheet(); else XuatCore(); }
            catch (Exception ex) when (!(ex is OutOfMemoryException))
            {
                // handler Click chạy trên luồng chính Revit — không để ngoại lệ lọt ra (soát 23/11)
                NhatKy.Loi("Bốc KL: chuẩn bị xuất Excel", ex);
                _dangXuat = false;
                _oTrangThai.Text = "Không xuất được: " + ex.Message;
            }
            finally
            {
                if (!_dangXuat) KetThucTienTrinh(false);
            }
        }

        void DatNutXuat(bool bat)
        {
            _nutXuat.IsEnabled = bat;
            if (_nutThemSheet != null) _nutThemSheet.IsEnabled = bat;
        }

        void ChonTepThemSheet()
        {
            var chon = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Chọn file Excel để thêm sheet KL",
                Filter = "Excel có macro (*.xlsm)|*.xlsm",
                CheckFileExists = true,
                InitialDirectory = Path.GetDirectoryName(_tuyChon.TepExcelCaNhan),
                FileName = Path.GetFileName(_tuyChon.TepExcelCaNhan),
            };
            if (chon.ShowDialog(this) != true) return;
            string tep = chon.FileName;
            if (DangKhoa(tep))
            {
                _oTrangThai.Text = "Tệp đang mở hoặc bị khóa. Đóng tệp Excel rồi thử lại.";
                return;
            }
            _tuyChon.TepExcelCaNhan = tep;
            LuuTuyChon();
            ChayXuat(tep, tep, XuatExcelKL.TenSheet(_oSheet.Text), themSheet: true);
        }

        string TepMauXuat()
        {
            if (File.Exists(_tuyChon.TepMau)) return _tuyChon.TepMau;
            var macDinh = Path.Combine(Path.GetDirectoryName(typeof(CuaSoKL).Assembly.Location) ?? "", "MAU_KL_ONG_GIO.xlsm");
            return File.Exists(macDinh) ? macDinh : null;
        }

        void XuatCore()
        {
            var tepMau = TepMauXuat();
            if (tepMau == null || Keyboard.Modifiers == ModifierKeys.Shift)
            {
                var mo = new Microsoft.Win32.OpenFileDialog
                {
                    Title = "Chọn file KL tổng làm MẪU (tool chỉ chép, không ghi vào file này)", Filter = "Excel có macro (*.xlsm)|*.xlsm|Excel (*.xlsx)|*.xlsx",
                    CheckFileExists = true,
                };
                if (mo.ShowDialog(this) != true) return;
                tepMau = mo.FileName;
                _tuyChon.TepMau = tepMau;
                LuuTuyChon();
            }
            string thuMuc = _tuyChon.ThuMucXuat;
            if (string.IsNullOrWhiteSpace(thuMuc) || !Directory.Exists(thuMuc))
            {
                // dự án có thể đã đóng khi cửa sổ (không chặn) còn mở → PathName ném InvalidObjectException
                string duAn = _doc != null && _doc.IsValidObject ? _doc.PathName : null;
                thuMuc = !string.IsNullOrEmpty(duAn) ? Path.GetDirectoryName(duAn) : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            }
            string sheet = XuatExcelKL.TenSheet(_oSheet.Text);
            string tenTep = string.Concat(("KL ong gio - " + sheet).Select(ch => Path.GetInvalidFileNameChars().Contains(ch) ? ' ' : ch)).Trim();
            var luu = new Microsoft.Win32.SaveFileDialog
            {
                Title = "Lưu KL ống gió", Filter = "Excel có macro (*.xlsm)|*.xlsm", InitialDirectory = thuMuc, OverwritePrompt = true,
                FileName = tenTep + " - " + DateTime.Now.ToString("yyyyMMdd_HHmm", CultureInfo.InvariantCulture) + ".xlsm",
            };
            if (luu.ShowDialog(this) != true) return;
            var tepRa = luu.FileName;
            if (string.Equals(Path.GetFullPath(tepRa), Path.GetFullPath(tepMau), StringComparison.OrdinalIgnoreCase))
            {
                _oTrangThai.Text = "Không ghi đè lên chính file mẫu — chọn tên khác.";
                return;
            }
            // ghi đè: KHÔNG xoá trước — lệnh xuất ra tệp tạm, xong + đọc lại xong mới thay; tệp cũ vào Thùng rác (ổ không có Thùng rác — ổ mạng /
            // USB — thì giữ tệp cũ, bản mới lưu tên "(2)"). Tệp đang mở thì báo ngay.
            if (File.Exists(tepRa) && DangKhoa(tepRa))
            {
                _oTrangThai.Text = "Tệp \"" + Path.GetFileName(tepRa) + "\" đang mở / bị khoá — đóng tệp đó hoặc chọn tên khác.";
                return;
            }
            _tuyChon.ThuMucXuat = Path.GetDirectoryName(tepRa);
            LuuTuyChon();
            ChayXuat(tepMau, tepRa, sheet, themSheet: false);
        }

        void ChayXuat(string tepMau, string tepRa, string sheet, bool themSheet)
        {
            _dangXuat = true;
            HienDangDoc(2, "Đang chuẩn bị bảng xuất…", veNgay: true);
            var moiGhep = BangMoiGhepExcel.Doc(tepMau);
            foreach (var hang in _hang.Where(h => !h.LaTieuDe))
            {
                hang.KieuMoiGhep = moiGhep.Tinh(hang.Dong);
                hang.Bao(nameof(HangKL.KieuMoiGhep));
            }
            var muc = _kq.Muc;
            string cotExcelAn = _tuyChon.CotExcelAn ?? string.Join(",", XuatExcelKL.CotHienThi.Where(c => c.AnMacDinh).Select(c => c.Cot));

            var luong = new Thread(() =>
            {
                KetQuaXuatKL kq = null;
                string loi = null;
                try { kq = XuatExcelKL.Xuat(muc, tepMau, tepRa, sheet, (phanTram, nhan) => Dispatcher.BeginInvoke(new Action(() => CapNhatTienTrinh(phanTram, nhan))), cotExcelAn, themSheet); }
                catch (Exception ex) when (!(ex is OutOfMemoryException))
                {
                    NhatKy.Loi("Bốc KL: xuất Excel", ex);
                    loi = ex.InnerException?.Message ?? ex.Message;
                }
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (loi != null)
                    {
                        _dangXuat = false;
                        _oTrangThai.Text = "Không xuất được: " + loi;
                        KetThucTienTrinh(false);
                        return;
                    }
                    HienDangDoc(98, "Đang mở file Excel…", veNgay: true);
                    var thongBao = "Đã xuất " + kq.SoDong + " dòng → " + Path.GetFileName(kq.Tep) + " (sheet " + kq.Sheet + ")"
                        + (kq.Dat ? " · đọc lại khớp 100 %" : " · " + kq.Lech.Count + " chỗ lệch: " + string.Join(" | ", kq.Lech.Take(3)))
                        + (string.IsNullOrWhiteSpace(kq.KiemTong) ? "" : " · Tổng: " + kq.KiemTong)
                        + (kq.GhiChu.Count > 0 ? " · " + string.Join(" · ", kq.GhiChu) : "");
                    try { XuatExcelKL.MoTepDaXuat(kq); }
                    catch (Exception ex) when (ex is System.ComponentModel.Win32Exception || ex is InvalidOperationException)
                    {
                        NhatKy.Loi("Bốc KL: mở tệp xuất", ex);
                        thongBao += " · Không mở được Excel: " + ex.Message;
                    }
                    _oTrangThai.Text = thongBao;
                    _dangXuat = false;
                    KetThucTienTrinh(true);
                }));
            });
            luong.SetApartmentState(ApartmentState.STA);
            luong.IsBackground = true;
            luong.Start();
        }

        static bool DangKhoa(string tep)
        {
            try
            {
                using (new FileStream(tep, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) return false;
            }
            catch (IOException) { return true; }
            catch (UnauthorizedAccessException) { return true; }
        }

        /// <summary>Bộ thử: xuất thẳng (không hộp thoại chọn tệp), chờ xong.</summary>
        internal static KetQuaXuatKL XuatThu(KetQuaKL kq, string tepMau, string tepRa, string sheet)
        {
            KetQuaXuatKL ra = null;
            Exception loi = null;
            var t = new Thread(() =>
            {
                try { ra = XuatExcelKL.Xuat(kq.Muc, tepMau, tepRa, sheet, null); }
                catch (Exception ex) when (!(ex is OutOfMemoryException)) { loi = ex; }
            });
            t.SetApartmentState(ApartmentState.STA);
            t.Start();
            t.Join();
            if (loi != null) throw new InvalidOperationException("Xuất Excel lỗi: " + loi.Message, loi);
            return ra;
        }
    }

    /// <summary>Việc cần ngữ cảnh API Revit từ cửa sổ không chặn (làm mới danh sách KL) — ExternalEvent tạo lúc khởi động.</summary>
    internal sealed class ViecRevitKL : Autodesk.Revit.UI.IExternalEventHandler
    {
        static readonly ViecRevitKL Mot = new ViecRevitKL();
        static Autodesk.Revit.UI.ExternalEvent _suKien;
        Action<Autodesk.Revit.UI.UIApplication> _viec;

        public static void TaoSuKien() => _suKien = Autodesk.Revit.UI.ExternalEvent.Create(Mot);

        public static bool Yeu(Action<Autodesk.Revit.UI.UIApplication> viec)
        {
            if (_suKien == null || Mot._viec != null) return false;
            Mot._viec = viec;
            var kq = _suKien.Raise();
            if (kq == Autodesk.Revit.UI.ExternalEventRequest.Accepted || kq == Autodesk.Revit.UI.ExternalEventRequest.Pending) return true;
            Mot._viec = null;
            return false;
        }

        public void Execute(Autodesk.Revit.UI.UIApplication app)
        {
            var v = _viec;
            _viec = null;
            v?.Invoke(app);
        }

        public string GetName() => "HT2 – Bốc KL: tìm tuyến và đọc mô hình";
    }
}
