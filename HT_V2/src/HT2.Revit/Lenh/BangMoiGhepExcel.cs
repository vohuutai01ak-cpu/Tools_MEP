using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Xml.Linq;
using HT2.Core.KhoiLuong;
using HT2.Revit.Khung;

namespace HT2.Revit.Lenh
{
    /// <summary>Đọc bảng điều kiện của mẫu Excel và tính cùng quy tắc với cột Q.</summary>
    internal sealed class BangMoiGhepExcel
    {
        static readonly XNamespace Xl = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        static readonly XNamespace QuanHe = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

        static readonly BangMoiGhepExcel MacDinh = new BangMoiGhepExcel(
            new[] { (0d, "TDC"), (2500d, "V5") },
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["G3"] = "Bẻ tai/ trơn", ["B1"] = "Trơn", ["B2"] = "Trơn", ["D"] = "Trơn",
                ["D1"] = "Trơn", ["D2"] = "Trơn", ["D3"] = "Trơn", ["D4"] = "Trơn",
            });

        readonly (double Canh, string Kieu)[] _canh;
        readonly Dictionary<string, string> _ma;

        BangMoiGhepExcel((double Canh, string Kieu)[] canh, Dictionary<string, string> ma)
        {
            _canh = canh;
            _ma = ma;
        }

        public static BangMoiGhepExcel Doc(string tep)
        {
            if (!File.Exists(tep)) return MacDinh;
            try
            {
                using (var stream = new FileStream(tep, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (var zip = new ZipArchive(stream, ZipArchiveMode.Read))
                {
                    XDocument xml(string path)
                    {
                        using (var source = zip.GetEntry(path)?.Open() ?? throw new InvalidDataException("Thiếu " + path))
                            return XDocument.Load(source);
                    }

                    var sheet = xml("xl/workbook.xml").Descendants(Xl + "sheet").FirstOrDefault(x => (string)x.Attribute("name") == "ĐK BỐC KL");
                    if (sheet == null) throw new InvalidDataException("Không có sheet ĐK BỐC KL.");
                    var rel = (string)sheet.Attribute(QuanHe + "id");
                    var target = (string)xml("xl/_rels/workbook.xml.rels").Root.Elements()
                        .First(x => (string)x.Attribute("Id") == rel).Attribute("Target");
                    var sheetPath = new Uri(new Uri("https://xlsx.local/xl/workbook.xml"), target).AbsolutePath.TrimStart('/');
                    var cell = xml(sheetPath).Descendants(Xl + "c").ToDictionary(x => (string)x.Attribute("r"));
                    string[] chuoi = zip.GetEntry("xl/sharedStrings.xml") == null ? Array.Empty<string>()
                        : xml("xl/sharedStrings.xml").Root.Elements(Xl + "si").Select(Chuoi).ToArray();

                    string lay(string o)
                    {
                        if (!cell.TryGetValue(o, out var x)) return null;
                        var v = (string)x.Element(Xl + "v");
                        var kieu = (string)x.Attribute("t");
                        if (kieu == "inlineStr") return Chuoi(x);
                        return kieu == "s" && int.TryParse(v, out var i) && i >= 0 && i < chuoi.Length ? chuoi[i] : v;
                    }

                    var bang = new List<(double, string)>();
                    for (int i = 21; i <= 25; i++)
                    {
                        var kieu = lay("E" + i);
                        if (double.TryParse(lay("B" + i), NumberStyles.Float, CultureInfo.InvariantCulture, out double canh) && !string.IsNullOrWhiteSpace(kieu))
                            bang.Add((canh, kieu));
                    }
                    if (bang.Count == 0) throw new InvalidDataException("Thiếu quy tắc mối ghép B21:E25.");
                    var ma = new Dictionary<string, string>(StringComparer.Ordinal);
                    for (int i = 6; i <= 22; i++)
                    {
                        var key = lay("H" + i);
                        if (!string.IsNullOrEmpty(key) && !ma.ContainsKey(key)) ma.Add(key, lay("I" + i));
                    }
                    return new BangMoiGhepExcel(bang.OrderBy(x => x.Item1).ToArray(), ma);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is InvalidDataException || ex is UnauthorizedAccessException
                || ex is System.Xml.XmlException || ex is InvalidOperationException || ex is UriFormatException || ex is ArgumentException)
            {
                NhatKy.Loi("Bốc KL: đọc bảng mối ghép từ mẫu Excel", ex);
                return MacDinh;
            }
        }

        static string Chuoi(XElement x) => string.Concat(x.Descendants(Xl + "t").Select(t => t.Value));

        string Tra(double canh)
        {
            for (int i = _canh.Length - 1; i >= 0; i--)
                if (canh >= _canh[i].Canh) return _canh[i].Kieu;
            return null;
        }

        public string Tinh(DongKL d)
        {
            if (d == null || string.IsNullOrEmpty(d.Ma)) return null;
            double a = Math.Max(d.D ?? 0, d.E ?? 0), fg = Math.Max(d.F ?? 0, d.G ?? 0);
            double b = fg > 0 ? fg : a, hi = Math.Max(d.H ?? 0, d.I ?? 0);
            string x = Tra(a);
            switch (d.Ma)
            {
                case "T": case "Z": return x;
                case "B": return x == null ? null : x + "/ bít đầu";
                case "G1":
                    var nhanh = Tra(b);
                    return nhanh == null ? null : "Bẻ tai/ " + nhanh;
                case "G2": return x == null ? null : x + "/ trơn";
                case "C": if (fg == 0) return x; goto case "G";
                case "G": case "C1": case "CB":
                    var y = Tra(b);
                    var z = d.Ma == "CB" ? Tra(hi > 0 ? hi : a) : y;
                    if (x == null || y == null || z == null) return null;
                    if (x == y && y == z) return x;
                    return d.Ma == "CB" ? x + "/ " + y + "/ " + z : x + "/ " + y;
                default: return _ma.TryGetValue(d.Ma, out var kieu) ? kieu : null;
            }
        }
    }
}
