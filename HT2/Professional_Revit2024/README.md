# HT2 Professional · Revit 2024

[Build Windows x64](build/) · [Mã nguồn](src/) · [Mã băm SHA-256](SHA256.csv) · [Phát hành bản vẽ R7.9](../PhatHanh/QA929-R7.9-Revit2024/)

## Cài đặt

1. Tải [ZIP nhánh main](https://github.com/vohuutai01ak-cpu/Tools_MEP/archive/refs/heads/main.zip), giải nén và mở `HT2/Professional_Revit2024`. Đóng Revit 2024 trước khi thay bản đang dùng.
2. Sao lưu thư mục HT2 và tệp đăng ký cũ ra ngoài thư mục Addins. Chép **toàn bộ** thư mục `build` tới vị trí cố định, giữ cả `Family`, `Families`, các RFA và tệp SCR.
3. Sao chép [HT2.addin.template](build/HT2.addin.template) thành `%APPDATA%\Autodesk\Revit\Addins\2024\HT2.addin`. Trong bản sao, đổi nội dung thẻ `Assembly` thành đường dẫn đầy đủ tới `HT2.Pro.Single.dll`. Chỉ đăng ký một lần, kể cả khi máy có bản dùng chung trong ProgramData.
4. Mở Revit 2024 rồi kiểm tra tab HT2 trên bản sao dự án. Để dùng Phát hành R7.9, cài riêng theo [hướng dẫn R7.9](../../README.md#cài-đặt-r79). Muốn quay lại, đóng Revit và khôi phục bộ đã sao lưu.

## Hướng dẫn từng công cụ

- [Dựng hình 3D](docs/Dung3D.md)
- [Đổi kiểu và chia đốt](docs/DoiKieu.md)
- [Đổi Level MEP](docs/Level.md)
- [Đặt giá đỡ](docs/GiaDo.md)
- [Bóc KL MEP](docs/BocKL.md)
- [Kết quả lần trước](docs/KetQua.md)
- [Nhật ký](docs/NhatKy.md)
- [Dim MEP](docs/Dim.md)

### Công cụ tuyến MEP

Mở bảng Công cụ tuyến MEP rồi chọn thẻ tương ứng.

- [Combine](docs/Common.md)
- [Ống gió](docs/Duct.md)
- [Ống nước](docs/Pipe.md)
- [PCCC](docs/Fire.md)
- [Máng cáp](docs/Tray.md)
- [Fabrication](docs/Fabrication.md)

## Nguồn và phạm vi kiểm tra

| Thành phần | Mốc mã nguồn Revit 2024 |
| --- | --- |
| [Main](src/Main/) và [Core](src/Core/) | Nhánh QA887, gồm Đổi kiểu và Giá đỡ từ QA866, Bóc KL QA887 |
| [Dim](src/Dim/) | QA883 |
| [Level](src/Level/) và [Single](src/Single/) | Đổi Level và điểm nạp chung, không gán số QA riêng |
| [Route](src/Route/) | QA922 gồm Combine912, Tap904 và 22 lệnh PCCC với [hình HT2](src/Route/FireArt.cs) |

Gói công khai biên dịch lại từ các mốc trên. Đã đối chiếu hai lần build, kiểm tra thứ tự Bóc KL và kết xuất 22 sơ đồ cùng biểu tượng PCCC. Chưa kiểm thử toàn bộ lệnh trong Revit với gói tích hợp này. Bản QA925 dành cho Revit 2022 nằm ngoài phạm vi gói.

## Biên dịch và kiểm tra

Cần Windows x64, .NET Framework 4.8, .NET SDK 10 và thư viện từ Revit 2024 đã cài. Mở PowerShell tại thư mục này. Dùng thư mục đầu ra riêng đã tồn tại để chạy bài thử thứ tự, tránh ghi đè DLL đi kèm.

```powershell
New-Item -ItemType Directory -Path .\CheckBuild
.\Build.ps1 -Output .\CheckBuild
.\tests\Test.ps1 -Bin .\CheckBuild
```

Dùng `-Revit` để chỉ thư mục Revit khác mặc định và `-DotNet` cho đường dẫn dotnet.exe trong Build.ps1. Chạy `.\Build.ps1` không đối số sẽ ghi lại 6 DLL trong build. Đối chiếu SHA256.csv trên gói gốc trước khi build lại. Kết quả biên dịch có thể khác mã băm khi phiên bản compiler hoặc thư viện thay đổi.
