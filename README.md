# 524K0015-SE-Lab07-Razor
Trần Hoàng Anh - 524K0015. Software Engineering, Tôn Đức Thắng University.

## Run
Visual Studio 2026; .NET 8 SDK và .NET Framework 4.8 targeting pack khi có project net48. Mở 524K0015-SE-Lab07-Razor.sln, restore NuGet, chọn Startup Project. LocalDB mặc định là `(localdb)\MSSQLLocalDB`. Xem HUONG_DAN_CHAY.md, chỉ dùng phần Lab 7.

Database First: chạy SQL trước; script Scaffold-Database.ps1 thực hiện reverse engineering trên LocalDB. Model/context hiện có là mapping theo schema.

## Validation
Các project đã được build bằng .NET SDK. Với app Core Lab7/8, đã kiểm tra CRUD/validation qua HTTP với SQLite tách riêng; vẫn cần chạy lại SQL Server LocalDB trên Windows. Các bước F5, ReportViewer, Selenium và Docker/cloud cần minh chứng runtime tương ứng. Không coi việc upload này là bằng chứng đã hoàn tất các bước đó.
