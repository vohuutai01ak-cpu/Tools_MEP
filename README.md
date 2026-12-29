# Tools_MEP

Công cụ MEP cho Revit và AutoCAD trên Windows.

| Bộ công cụ | Chức năng | Tài liệu |
| --- | --- | --- |
| [HT2 Professional](HT2/Professional_Revit2024/) | Dựng tuyến, đổi kiểu, giá đỡ, Bóc KL, Dim và công cụ tuyến MEP. | [Hướng dẫn từng tool](HT2/Professional_Revit2024/docs/) |
| [HT2 · Phát hành bản vẽ R7.9](HT2/PhatHanh/QA929-R7.9-Revit2024/) | Chọn Sheet theo bộ, cập nhật ngày trình và Rev, kiểm tra và xuất PDF/DWG trong Revit 2024. | [Cài đặt R7.9](#cài-đặt-r79) · [Cách dùng](#cách-dùng) |
| [HTTools_CAD](HTTools_CAD/) | Add-in AutoCAD cho điều hòa thông gió, cấp thoát nước, PCCC, điện và các tác vụ dùng chung. | [Mã nguồn](HTTools_CAD/src/HTTools/Modules/) · [Build](HTTools_CAD/build.ps1) · [Cài đặt](HTTools_CAD/cai-dat.ps1) |

## HT2 Professional · Revit 2024

[Cài đặt và build](HT2/Professional_Revit2024/) · [6 DLL và family](HT2/Professional_Revit2024/build/) · [Mã nguồn](HT2/Professional_Revit2024/src/)

- Dựng và hiệu chỉnh gồm [Dựng hình 3D](HT2/Professional_Revit2024/docs/Dung3D.md) · [Đổi kiểu và chia đốt](HT2/Professional_Revit2024/docs/DoiKieu.md) · [Đổi Level MEP](HT2/Professional_Revit2024/docs/Level.md) · [Đặt giá đỡ](HT2/Professional_Revit2024/docs/GiaDo.md)
- Khối lượng và kiểm tra gồm [Bóc KL MEP](HT2/Professional_Revit2024/docs/BocKL.md) · [Kết quả lần trước](HT2/Professional_Revit2024/docs/KetQua.md) · [Nhật ký](HT2/Professional_Revit2024/docs/NhatKy.md) · [Dim MEP](HT2/Professional_Revit2024/docs/Dim.md)
- Công cụ tuyến MEP gồm [Combine](HT2/Professional_Revit2024/docs/Common.md) · [Ống gió](HT2/Professional_Revit2024/docs/Duct.md) · [Ống nước](HT2/Professional_Revit2024/docs/Pipe.md) · [PCCC](HT2/Professional_Revit2024/docs/Fire.md) · [Máng cáp](HT2/Professional_Revit2024/docs/Tray.md) · [Fabrication](HT2/Professional_Revit2024/docs/Fabrication.md)

[PCCC có bảng 22 lệnh theo kiểu nối và thông số](HT2/Professional_Revit2024/docs/Fire.md). Hình minh họa do HT2 vẽ lại.

## HT2 · Phát hành bản vẽ QA929 R7.9

**Revit 2024 → HT2 → Hồ sơ → Phát hành bản vẽ**

| Chức năng | Cách dùng và kết quả |
| --- | --- |
| Chọn bộ bản vẽ | Chọn một Sheet mẫu để tìm bộ cùng nhóm trong Project Browser. Kiểm tra khối, tầng, hệ và số Sheet đã tích. Dùng **Phân nhóm…** khi cần chỉnh nhóm xuất. |
| Ngày trình và Rev | Nhập ngày, Rev chung hoặc Rev riêng cho từng bộ. Đối chiếu cột **Rev hiện tại**. Với bộ WEC trình lần đầu, kiểm tra lịch sử rồi xác nhận Rev `00` nếu phù hợp. |
| Kiểm tra trước | Kiểm tra khung tên, ngày và Rev, mẫu xuất, đường dẫn, trùng tên, liên kết và dấu hiệu lệch tầng hoặc zone. Xử lý các dòng **Cần sửa** rồi kiểm tra lại. |
| Xem thử 1 Sheet | Kiểm tra khung, logo, khổ giấy và tỷ lệ trên một Sheet theo dữ liệu hiện có. |
| Chỉ cập nhật | Ghi ngày và Rev vào dự án theo các trường đã chọn, không xuất tệp. |
| Chỉ xuất | Xuất theo khung tên hiện tại, bỏ qua các giá trị ngày và Rev vừa nhập. |
| Cập nhật và xuất | Ghi và kiểm tra thông tin khung tên trước khi xuất. |
| Chuẩn bị trước | Tạo trước bộ tệp trong phiên Revit. Khi xuất lại, HT2 kiểm tra dữ liệu để dùng lại phần còn hợp lệ. Nếu không xác minh được, công cụ có thể xuất lại cả bộ. |
| PDF gộp | Tạo một PDF cho mỗi bộ theo thứ tự Sheet. Dùng mẫu PDF của dự án và kiểm tra cảnh báo thu phóng. |
| DWG | Mặc định **1 tệp / Sheet**, tên theo mã và tên Sheet. Chọn **Gộp Layout** để gom nhiều Sheet vào một DWG. Thư mục bàn giao chỉ nhận PDF và DWG. |

> **Lưu ý khi ghi vào dự án.** Các thao tác ghi thay đổi dữ liệu trong Revit. **Chuẩn bị trước** cũng có thể ghi nếu bật cập nhật và xác nhận. Công cụ không tự lưu dự án. Hãy thử trên bản sao, đối chiếu khung tên rồi mới lưu hoặc đồng bộ với central.

## Cài đặt R7.9

Dùng **Windows x64 và Revit 2024**. Gói đã có DLL, có thể cài trực tiếp. Để xuất DWG, R7.9 kiểm tra AutoCAD 2026 Core Console tại `C:\Program Files\Autodesk\AutoCAD 2026\accoreconsole.exe`. Nếu chỉ xuất PDF, bỏ chọn DWG.

### 1. Lấy bộ build

[Tải ZIP nhánh main](https://github.com/vohuutai01ak-cpu/Tools_MEP/archive/refs/heads/main.zip), giải nén rồi mở [HT2 → PhatHanh → QA929-R7.9-Revit2024](HT2/PhatHanh/QA929-R7.9-Revit2024/). Giữ các tệp sau trong một thư mục cố định, ví dụ `C:\HT2\R79`.

| Tệp | Vai trò |
| --- | --- |
| `HT2.Issue.R79.2024.dll` | Add-in Phát hành cho Revit 2024 |
| `HT2Layout.dll` | Xử lý DWG, Layout và logo. Đặt cạnh DLL Revit |
| `QA929R79_2024.addin.template` | Mẫu đăng ký nút trong Revit |
| `SHA256.csv` | Mã kiểm tra hai DLL |

Mở PowerShell tại thư mục chứa các tệp và kiểm tra trước khi cài.

```powershell
$ErrorActionPreference = 'Stop'
$files = Import-Csv -LiteralPath .\SHA256.csv
foreach ($name in 'HT2.Issue.R79.2024.dll', 'HT2Layout.dll') {
    $entry = @($files | Where-Object { $_.Name -eq $name })
    $hash = (Get-FileHash -LiteralPath $name -Algorithm SHA256).Hash
    if ($entry.Count -ne 1 -or $entry[0].Hash -ne $hash) { throw "Sai tệp $name" }
    Write-Output "OK $name"
}
```

### 2. Đăng ký với Revit

1. Lưu công việc và đóng Revit 2024. Nếu đã dùng bản Phát hành cũ, sao lưu và chuyển riêng tệp `.addin` của bản đó ra ngoài thư mục Addins để tránh trùng nút. Giữ nguyên các add-in khác.
2. Sao chép `QA929R79_2024.addin.template` thành **`QA929R79_2024.addin`**. Bật hiển thị đuôi tệp để tránh lưu thành `.addin.txt`.
3. Mở bản sao bằng trình soạn thảo văn bản. Chỉ thay dòng `Assembly` bằng đường dẫn thực tế tới DLL Revit. Ví dụ khi dùng thư mục ở bước 1, dòng này là

   ```xml
   <Assembly>C:\HT2\R79\HT2.Issue.R79.2024.dll</Assembly>
   ```

4. Lưu tệp `.addin` đã chỉnh vào `%APPDATA%\Autodesk\Revit\Addins\2024\`. Giữ hai DLL ở thư mục cố định.
5. Mở Revit 2024. Nếu Revit hỏi, kiểm tra nguồn và chọn **Load Once** để thử. Mở bản sao dự án, vào **HT2 → Hồ sơ → Phát hành bản vẽ**. Thanh tiêu đề phải hiện **R7.9**.

Để gỡ hoặc quay lại bản trước, đóng Revit, chuyển riêng `QA929R79_2024.addin` ra ngoài thư mục Addins và khôi phục tệp đăng ký cũ nếu cần.

## Cách dùng

1. Chọn Sheet mẫu, kiểm tra danh sách và số lượng từng bộ. Ví dụ, một bộ ống gió tầng 2 có 7 Sheet sẽ cho **1 PDF 7 trang + 7 DWG** khi chọn PDF gộp và DWG riêng.
2. Chọn mẫu PDF và DWG có sẵn trong Revit. Với DWG, dùng mẫu gộp các View trong từng Sheet để tránh Xref. Đây là thiết lập riêng với tùy chọn gộp nhiều Layout.
3. Nếu cần ghi, bật **Ghi ngày và Rev vào khung tên**, chọn **Chọn trường…** và kiểm tra ngày, Rev từng bộ. Nếu chỉ cần in đúng dữ liệu đang có, chọn **Chỉ xuất**.
4. Chọn thư mục đích, xem tên tệp dự kiến và bấm **Kiểm tra trước**. Sau khi sửa lỗi, kiểm tra lại và **Xem thử 1 Sheet**.
5. Chạy thao tác đã chọn. Đợi báo hoàn tất, bấm **OK** rồi đối chiếu số trang PDF, số DWG hoặc Layout và ngày, Rev trên khung.

### Tệp xuất được xếp ở đâu?

Khi chọn một khối và tầng, tệp nằm trực tiếp trong `PDF` và `DWG`. Khi chọn nhiều khối hoặc tầng, mỗi định dạng được chia theo khối và tầng. Các bộ DUCT và PIPE cùng tầng nằm chung trong thư mục của định dạng đó.

```text
Thu_muc_da_chon/
├── PDF/
│   └── TH1B/
│       ├── TANG_01/
│       └── TANG_02/
└── DWG/
    └── TH1B/
        ├── TANG_01/
        └── TANG_02/
```

### Khi gặp cảnh báo

| Hiện tượng | Kiểm tra |
| --- | --- |
| Không có nút hoặc hiện bản cũ | Kiểm tra đuôi `.addin`, đường dẫn `Assembly` và đăng ký trùng trong Addins 2024 của người dùng hoặc máy. |
| Rev chưa rõ hoặc khác nhau trong bộ | Kiểm tra từng Sheet, trường được liên kết với nhãn trên khung và Rev riêng. Chế độ **WEC · REVISION + lịch sử** dành cho các mẫu [khung WEC hỗ trợ](HT2/PhatHanh/QA929-R7.9-Revit2024/Wec.cs). Với Revision gốc Revit, cần có Revision phù hợp ngày và số. |
| PDF sai tỷ lệ | Đối chiếu kích thước khung với khổ giấy và mẫu in. Kiểm tra Zoom 100% nếu cần đúng tỷ lệ. |
| Không thể xuất DWG | Kiểm tra đường dẫn Core Console, vị trí `HT2Layout.dll`, bảng Layer và tùy chọn Xref của mẫu. |
| Trùng tên tệp | Chọn thư mục trống hoặc đổi nơi lưu rồi kiểm tra lại. |

## Mã nguồn và biên dịch

- **HT2 R7.9** — [Hướng dẫn build và kiểm tra DLL](HT2/PhatHanh/QA929-R7.9-Revit2024/README.md) · [Build.ps1](HT2/PhatHanh/QA929-R7.9-Revit2024/Build.ps1) · [Mã kiểm tra SHA-256](HT2/PhatHanh/QA929-R7.9-Revit2024/SHA256.csv).
- **HTTools_CAD** — cài .NET SDK 10, cho phép khôi phục NuGet và chạy `& .\HTTools_CAD\build.ps1` từ thư mục gốc để tạo gói trong `HTTools_CAD/dist`.

[Giấy phép MIT](LICENSE)
