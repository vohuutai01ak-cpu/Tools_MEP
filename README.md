# Tools_MEP

Mã nguồn các add-in MEP cho AutoCAD và Revit trên Windows.

| Thư mục | Nội dung |
| --- | --- |
| `HTTools_CAD` | Add-in HTTools cho AutoCAD, kèm tệp đóng gói và cài đặt. |
| `HT_V2` | Add-in HT2 cho Revit, thư viện Core, unit test và family HT2. |

## Biên dịch

Cài .NET SDK 10 và cho phép khôi phục các gói NuGet được khai báo trong dự án. Cần cài AutoCAD hoặc Revit tương ứng để chạy add-in.

```powershell
# AutoCAD: build và tạo gói trong HTTools_CAD/dist
& .\HTTools_CAD\build.ps1

# Revit 2024: chạy unit test rồi build add-in
& .\HT_V2\build.ps1 -Versions 2024

# Chỉ chạy unit test HT2.Core
dotnet test .\HT_V2\tests\HT2.Core.Tests\HT2.Core.Tests.csproj -c Release
```

Giấy phép mã nguồn của kho: [MIT](LICENSE).
