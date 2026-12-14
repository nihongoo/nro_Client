# Tài khoản đã lưu

Mục **Quản lý tài khoản** trong tab **Chức năng** và ở màn chọn máy chủ dùng cùng một danh sách trên thiết bị. Mỗi tài khoản có nhãn nhân vật và máy chủ. Sau khi đăng nhập bằng mật khẩu, chọn **Nhớ tài khoản này**, hoặc dùng **Thêm tài khoản** để đăng nhập và lưu trong cùng luồng. Tài khoản khách phải liên kết email và đăng nhập bằng mật khẩu mới lưu được.

## Bật cho một máy chủ

1. Áp dụng migration `sql/20261210_remembered_accounts.sql` cho database của máy chủ.
2. Cấp chứng chỉ cho tên DNS mà client dùng để kết nối. Máy chủ Java cần keystore và chuỗi chứng chỉ đầy đủ. Cấu hình JSSE `javax.net.ssl.keyStore`, `javax.net.ssl.keyStoreType` và mật khẩu keystore thông qua cấu hình bảo mật của tiến trình Java. Đặt `NRO_REMEMBERED_TLS_PORT` bằng cổng game để phục vụ cả client TLS và client cũ trên cùng cổng.
3. Trước khi build Unity, tạo `Assets/Resources/RememberedAccountServers.txt`. Mỗi dòng ghi tên DNS từ danh sách máy chủ, cổng game thường và cổng TLS, ngăn cách bằng dấu phẩy. Ví dụ `nro.example.com,14445,14445`.
4. Kiểm tra trên môi trường thử với hai tài khoản đã liên kết. Đăng nhập A và lưu, thêm B, khởi động lại game rồi chọn A và B. Kiểm tra sai mật khẩu, token hết hạn, mất mạng khi chuyển, đổi mật khẩu và gỡ tài khoản.

Client xác minh chứng chỉ bằng kho tin cậy của nền tảng và giữ kết nối TLS trên máy chủ đã cấu hình. Màn **Quản lý tài khoản** luôn hiện. Nếu build chưa cấu hình máy chủ, dòng **Thêm tài khoản** ghi **Chưa bật** và người chơi vẫn có thể đăng nhập thủ công.

### Chạy qua IP LAN trên Windows

Chạy `powershell -File scripts/Initialize-RememberedLanTls.ps1 -HostAddress <IP LAN>` trong repo server. Script dùng chung cổng game 14445 theo mặc định. Với một LAN đã cấu hình, script giữ chứng chỉ hiện tại khi chuyển cổng. Sau khi áp dụng migration, compile và khởi động lại server, dùng dòng công khai trong `build/account-tls/client-config.txt` để cấu hình `Assets/Resources/RememberedAccountServers.txt` rồi rebuild client. Client kiểm tra mã SHA-256, địa chỉ IP và thời hạn của chứng chỉ.

## Dữ liệu và vòng đời

- Client lưu thông tin hiển thị riêng với token. Token dùng DPAPI theo người dùng Windows, Android Keystore từ API 23 hoặc Keychain chỉ trên thiết bị iOS. Mật khẩu nhập qua luồng thêm tài khoản chỉ dùng cho lần đăng nhập đó.
- Server lưu hash của token và thay token sau mỗi lần dùng thành công. Phiên hết hạn sau 30 ngày không sử dụng. Đổi mật khẩu hoặc khóa tài khoản làm phiên cũ mất hiệu lực.
- **Gỡ khỏi thiết bị** xóa phiên đăng nhập đã lưu cục bộ. Khi đang có kết nối TLS đến đúng máy chủ, client gửi thêm yêu cầu thu hồi phiên tương ứng. Hồ sơ và nhân vật vẫn tồn tại trên máy chủ.
