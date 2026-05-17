
## Requirements
- Visual Studio 2026
- .NET 6.0 (Windows)
- MySQL Server + MySQL Workbench
- NuGet Packages: `MySql.Data`, `QRCoder`
## step by step
### 1. Database
1. Open xampp mysql and MySQL Workbench
2. Run the script file from `Database/create_database.sql`
### 2. Connection
- Open `Config/connection_string.txt`
- Edit your MySQL credentials
- Apply the same change in `Form1.cs` to `connectionString` variable
### 3. Run
1. Open `LostFoundQRSystem.sln` in Visual Studio
2. Restore NuGet packages, right-click solution to Restore
3. run

## Folder Structure
```
LostFoundQRSystem/
├── Database/create_database.sql
├── Config/connection_string.txt
├── Screenshots/ui.png
├── LostFoundQRSystem.sln
└── README.md
```
