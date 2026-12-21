# Mã sinh viên: 202418915
# Họ tên:       Phạm Quốc Huy
# Đóng gói chương trình thành bản chạy được trên Windows 64-bit, không cần cài .NET.
$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot
$out = "publish/win-x64"

# Xóa bản cũ để không lẫn file thừa hoặc database đã chạy thử
if (Test-Path $out) { Remove-Item $out -Recurse -Force }

dotnet publish src/Kindergarten.Web -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o $out
if ($LASTEXITCODE -ne 0) { throw "Publish không thành công." }

# appsettings.json phải nằm cạnh file exe
if (-not (Test-Path "$out/appsettings.json")) { Copy-Item src/Kindergarten.Web/appsettings.json $out }

Compress-Archive -Path "$out/*" -DestinationPath publish/KindergartenApp_win-x64.zip -Force
Write-Host "Xong: $out/Kindergarten.Web.exe"
