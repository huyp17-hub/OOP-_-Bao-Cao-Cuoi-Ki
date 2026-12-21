#!/usr/bin/env bash
# Mã sinh viên: 202418915
# Họ tên:       Phạm Quốc Huy
# Đóng gói chương trình thành bản chạy được trên Windows 64-bit, không cần cài .NET.
set -euo pipefail
cd "$(dirname "$0")"
out=publish/win-x64

# Xóa bản cũ để không lẫn file thừa hoặc database đã chạy thử
rm -rf "$out"

dotnet publish src/Kindergarten.Web -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o "$out"

# appsettings.json phải nằm cạnh file exe
[ -f "$out/appsettings.json" ] || cp src/Kindergarten.Web/appsettings.json "$out/"
echo "Xong: $out/Kindergarten.Web.exe"
