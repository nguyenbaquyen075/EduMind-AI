# Thiết kế: Lãnh đạo hỏi và xử lý việc qua Telegram và app

Ngày 26/11/2026. Bản thiết kế, chưa sửa code. Liên quan: [nghien-cuu-viec-cho-duyet-ai.md](nghien-cuu-viec-cho-duyet-ai.md).

**Giao diện app do anh tự thiết kế** (bản phác thảo trước của em không dùng). Màu đang dùng ở khu quản lý SuDia: chính `#4F46E5`, đậm `#4338CA`, nhạt `#EEF2FF`, nền `#F4F5F7`, viền `#E2E5EA`, chữ `#111827` / `#4B5563` / `#6B7280`, font Inter.

## 1. Giả định

- "Lãnh đạo" là vai trò **Admin**. Giáo viên dùng chung bot, chỉ thấy khoá của mình (làm sau).
- "Đầy đủ quy trình" là mọi việc quản trị đều **bắt đầu được** từ điện thoại; việc nhạy cảm chuyển sang web để làm.
- App là **web cài lên điện thoại (PWA)**.
- Học viên không dùng bot.

## 2. Kiến trúc

```
Telegram ──long polling──┐
App (PWA) ───────────────┼──> SuDia.Web: kiểm quyền → xử lý nghiệp vụ → CSDL → nhật ký
Web hiện tại ────────────┘                     │
                                               └──> AI (chỉ hiểu câu hỏi và viết câu chữ)
```

- Mini App cần HTTPS có tên miền; chưa có thì các việc mức Mini App làm trên web.
- Bot chạy nền ngay trong SuDia.Web. Long polling nên không cần mở địa chỉ công khai.
- App và Mini App cần HTTPS có tên miền thật; `localhost` không dùng được trên điện thoại.
- **Việc phải làm trước:** nghiệp vụ quản trị đang viết trong controller (ví dụ ghi danh, đổi hạn, đổi vai trò). Cần tách ra service để web, bot và app dùng chung một chỗ kiểm tra.

## 3. Bảng quy trình

Telegram không chỉ để chat: có nút menu, thẻ duyệt và màn hình của SuDia mở ngay trong Telegram (Mini App).

Mức: **Hỏi** (chỉ đọc), **Xác nhận** (một thẻ), **Hai bước**, **Mini App** (mở form trong Telegram, đăng nhập như web).

| Nhóm | Việc | Mức |
|---|---|---|
| Tổng quan | Số liệu hôm nay, hoạt động gần đây | Hỏi |
| Báo cáo | Báo cáo theo ngày, theo khoá | Hỏi |
| Báo cáo | Xuất tệp báo cáo (có thể chứa dữ liệu cá nhân) | Mini App |
| Doanh thu | Xem doanh thu, đơn hàng | Hỏi |
| Doanh thu | Kiểm tra đơn với PayOS (có thể mở khoá học) | Xác nhận |
| Thông báo đơn | Xem; gửi lại | Hỏi; Xác nhận |
| Khoá học | Xem danh sách | Hỏi |
| Khoá học | Ẩn/hiện khoá, gán giáo viên | Xác nhận |
| Khoá học | Tạo, sửa nội dung và ảnh | Mini App |
| Ghi danh | Xem | Hỏi |
| Ghi danh | Thêm, đổi hạn | Xác nhận |
| Ghi danh | Huỷ | Hai bước |
| Gói học | Xem | Hỏi |
| Gói học | Tạo, sửa giá, xoá | Mini App |
| Người dùng | Tìm, xem tóm tắt | Hỏi |
| Người dùng | Khoá, mở khoá tài khoản | Hai bước |
| Người dùng | Tạo, sửa, đổi vai trò, đặt lại mật khẩu | Mini App |
| Học viên, giáo viên | Tiến độ, số bài chờ chấm | Hỏi |
| Bài tập | Tình trạng nộp và chấm | Hỏi |
| Lịch dạy | Lịch sắp tới | Hỏi |
| Trợ lý AI | Xem trạng thái; làm mới chỉ mục | Hỏi; Xác nhận |
| Việc chờ duyệt | Duyệt, bỏ (kèm lý do) | Xác nhận |

## 4. Hỏi đáp hoạt động thế nào

1. Lãnh đạo bấm nút menu hoặc nhắn tự do.
2. AI chỉ **chọn một công cụ có sẵn** và tham số (ví dụ "doanh thu, 7 ngày").
3. Code chạy truy vấn và tính số. AI không tự viết SQL, không tự tính.
4. Câu trả lời kèm nguồn và khoảng thời gian.
5. Câu yêu cầu thay đổi thì hiện thẻ xác nhận. Không bấm thì không có gì xảy ra.
6. AI lỗi hoặc hết lượt: nút menu và lệnh vẫn chạy, vì không cần AI.

## 5. An toàn

- **Liên kết tài khoản:** đăng nhập web, bấm "Kết nối Telegram", nhận mã dùng một lần hết hạn sau 10 phút. Người chưa liên kết không được trả lời gì về hệ thống.
- Kiểm vai trò và trạng thái khoá tài khoản **ở mỗi lần thao tác**.
- Chỉ làm việc trong chat riêng, không trong nhóm.
- Nút bấm có chữ ký và hạn; bấm hai lần chỉ thực hiện một lần.
- Tin nhắn đi qua máy chủ Telegram ở nước ngoài: không gửi mật khẩu, email, số điện thoại; gọi học viên bằng mã.
- AI chỉ nhận câu hỏi đã che thông tin cá nhân và số liệu tổng hợp. Vấn đề nhà cung cấp AI xem mục 2 của tài liệu nghiên cứu.
- Token bot để trong biến môi trường, không commit.
- Giới hạn số tin mỗi phút; ghi nhật ký mọi thao tác; có nút tắt bot.
- Mất điện thoại: gỡ liên kết trên web, hoặc khoá tài khoản.

## 6. Dữ liệu mới

| Bảng | Dùng cho |
|---|---|
| `LienKetTelegram` | Tài khoản nào gắn với Telegram nào, mã liên kết |
| `HopThuDi` | Tin chờ gửi, gửi lại khi Telegram lỗi |
| `TheXacNhan` | Thao tác đang chờ bấm, hạn, đã chạy chưa |
| `NhatKyThaoTac` | Ai làm gì, qua kênh nào, kết quả |
| `ViecChoDuyet` | Xem tài liệu nghiên cứu |

## 7. App

Anh tự thiết kế giao diện. Chức năng cần có: **Tổng quan**, **Việc chờ duyệt**, **Hỏi hệ thống**.

| Cách làm | Được | Mất |
|---|---|---|
| **PWA** (đề xuất) | Dùng lại đăng nhập và giao diện ASP.NET, một mã nguồn | Không lên kho ứng dụng; thông báo đẩy hạn chế hơn app thật, nhất là trên iPhone |
| App riêng (Flutter, .NET MAUI) | Trải nghiệm app thật, lên kho | Phải làm API và đăng nhập bằng token (hiện chỉ có cookie), thêm một mã nguồn |

## 8. Lộ trình

| Mốc | Nội dung | Xong khi |
|---|---|---|
| T1 | Tách nghiệp vụ ra service, bảng nhật ký | Web chạy như cũ, kiểm thử đạt |
| T2 | Liên kết Telegram, nút menu, báo cáo ngày (chỉ đọc) | Lãnh đạo nhận tóm tắt trên điện thoại |
| T3 | Hỏi tự do bằng tiếng Việt | Trả lời đúng bộ câu hỏi mẫu, kèm nguồn |
| T4 | Thẻ xác nhận, hai bước và Mini App | Người không đủ quyền không làm được; bấm đôi chạy một lần |
| T5 | Việc chờ duyệt (AI soạn) | Duyệt được trên web và Telegram |
| T6 | App PWA | Cài được trên điện thoại |

## 9. Cần quyết

1. "Lãnh đạo" chỉ là Admin, hay có thêm vai trò riêng chỉ xem (ví dụ Giám đốc)?
2. App: PWA hay app thật lên kho?
3. Đã có tên miền và máy chủ chạy thật chưa?
4. SuDia là đồ án/demo hay có học sinh thật?
