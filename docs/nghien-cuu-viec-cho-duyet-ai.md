# Nghiên cứu: AI soạn việc, giáo viên và quản lý chỉ duyệt

Ngày 26/11/2026. Mới nghiên cứu, chưa sửa code.

## 1. Kết luận

- **Làm được về kỹ thuật.** Phần AI chấm tự luận, AI soạn câu hỏi, phân tích bài hay sai, thông báo và chạy nền đã có. Phần thiếu chủ yếu là nơi lưu việc chờ duyệt và màn hình duyệt.
- **Cần xử lý trước: điều khoản Gemini.** SuDia dành cho học sinh THPT, trong khi điều khoản Gemini API không cho dùng trong ứng dụng hướng tới hoặc có khả năng được người dưới 18 tuổi truy cập. Điểm này áp dụng cho cả chatbot và các tính năng AI đang có.
- **Nên làm trước:** khung "Việc chờ duyệt" cùng việc chấm tự luận.

## 2. Rủi ro về nhà cung cấp AI và dữ liệu

Theo [Điều khoản bổ sung Gemini API](https://aistudio.google.com/docs/terms), hiệu lực 23/03/2026:

| Điểm | Nội dung |
|---|---|
| Độ tuổi | Người dùng API phải từ 18 tuổi. Không được dùng trong website/ứng dụng hướng tới hoặc có khả năng được người dưới 18 tuổi truy cập. Áp dụng cho cả gói trả phí. |
| Gói miễn phí | Google dùng nội dung gửi lên để cải thiện sản phẩm, người của Google có thể đọc. Google yêu cầu không gửi thông tin cá nhân. |
| Gói trả phí | Không dùng nội dung để cải thiện sản phẩm. |

Hệ quả:
- Bật trả phí giải quyết được hạn mức và việc dùng dữ liệu, **không** giải quyết được điều kiện độ tuổi.
- Bài tự luận là chữ học sinh tự viết, có thể chứa thông tin cá nhân dù hệ thống không gửi tên.

Hướng xử lý:
1. Chuyển sang nhà cung cấp cho phép phục vụ người dưới 18 tuổi. Dự án đã có nhà cung cấp thứ hai cho chatbot, nhưng **em chưa kiểm điều khoản của bên đó**, và `AiHocTapService` (chấm, soạn câu) hiện chỉ gọi được Gemini nên phải sửa.
2. Chỉ dùng cho demo/đồ án với dữ liệu giả, không đưa học sinh thật vào.
3. Chạy model nội bộ bằng Ollama (xem mục 4.1).

**Pháp lý Việt Nam** (nguồn thứ cấp, chưa đối chiếu văn bản gốc): Luật Bảo vệ dữ liệu cá nhân 91/2025/QH15 và [Nghị định 356/2025/NĐ-CP](https://english.luatvietnam.vn/decree-no-356-2025-nd-cp-dated-december-31-2025-of-the-government-detailing-a-number-of-articles-and-measures-for-the-implementation-of-the-law-on-p-422896-doc1.html) hiệu lực từ 01/01/2026. Gửi dữ liệu cho dịch vụ AI nước ngoài được coi là chuyển dữ liệu ra nước ngoài, có thể phải lập hồ sơ đánh giá tác động; dữ liệu trẻ em có thể cần đồng ý của cha mẹ. Vận hành thật thì nên hỏi người am hiểu pháp lý.

## 3. Từng việc: đã có gì, còn thiếu gì

### 3.1 Chấm tự luận (giá trị cao nhất, cỡ vừa)

- Đã có: `NhanXetTuLuanAsync` trả điểm, nhận xét, ý đúng, ý thiếu cho từng câu; nút "AI gợi ý chấm"; điểm chưa chấm là `DiemTuLuan = null`.
- Thiếu:
  - `BaiNopGiao` **không có cột nhận xét**, nên học viên không thấy nhận xét. Cần thêm cột (migration).
  - Chỉ lưu một tổng điểm tự luận cho cả bài, trong khi AI chấm theo từng câu. Nên lưu điểm từng câu.
  - Giáo viên tự chấm trước thì việc chờ duyệt phải tự đóng, không được ghi đè.
- Lượt AI: một lượt cho mỗi câu tự luận của mỗi bài nộp. Ví dụ 30 học sinh × 2 câu = 60 lượt.

### 3.2 Giao bài ôn theo phần hay sai (cỡ vừa)

- Đã có: `BaiLopHaySaiAsync`; `TaoCauHoiAsync` (có kiểm tra câu bằng code); bản nháp sẵn có (`BaiTapGiao.DaGiao = false`).
- Lưu ý:
  - Phân tích hiện chỉ tính câu làm ở luyện tập/đề thi (`CauTraLoi`), **không tính bài tập được giao**.
  - Bài giao đi tới **cả khoá**, không theo lớp.
  - Có thể lấy câu từ ngân hàng câu hỏi trước, thiếu mới gọi AI. Đỡ tốn lượt và câu đã được giáo viên duyệt.
  - Cần chống đề xuất lặp (ví dụ mỗi bài học tối đa một lần trong 14 ngày).

### 3.3 Nhắc học viên (cỡ nhỏ, không cần AI)

- Đã có: tự nhắc bài sắp đến hạn (≤ 48 giờ) và khoá sắp hết hạn (≤ 7 ngày).
- **Điều chỉnh so với đề xuất trước:** nhắc người trễ hạn là vô ích vì bài tập quá hạn bị chặn nộp. Nên đổi thành:
  - Đề xuất gia hạn khi nhiều người chưa nộp.
  - Nhắc học viên lâu không vào học.
- Lời nhắc dùng mẫu có sẵn là đủ.

### 3.4 Việc cho quản lý (đợt 2)

| Việc | Nhận xét |
|---|---|
| Báo cáo tuần | Số liệu do code tính (`AdminThongKeService`), AI chỉ viết nhận xét từ số tổng hợp, không cần dữ liệu cá nhân. |
| Mời gia hạn | Đã nhắc tự động; chỉ thêm được lời mời soạn riêng, giá trị thấp. |
| Đơn bất thường | Đã ghi `NhatKyDuyet` mức "Cần xem xét"; chỉ thiếu nút "Đã xem". Không cần AI. |

## 4. Thiết kế đề xuất

Một bảng `ViecChoDuyet`:

| Cột | Ý nghĩa |
|---|---|
| Loai | Chấm bài, giao bài ôn, nhắc việc |
| KhoaId | Để phân quyền: giảng viên chỉ thấy khoá của mình (như `KhoaCuaToi`) |
| KhoaDuyNhat | Chống tạo trùng |
| NoiDungJson, LyDo | Bản nháp và lý do đề xuất |
| TrangThai | Chờ AI, Chờ duyệt, Đã duyệt, Đã bỏ, Hết hiệu lực, Lỗi |
| NguoiDuyetId, thời điểm | Nhật ký ai duyệt, lúc nào |

Luồng: worker quét việc → gọi AI → lưu nháp → báo chuông → người duyệt → thực hiện qua đúng logic hiện có → ghi nhật ký.

Quy tắc:
- Không có người duyệt thì không có gì được thực hiện.
- Chấm điểm duyệt từng bài; việc khác cho duyệt nhiều mục.
- AI lỗi hoặc hết lượt: giữ trạng thái "Chờ AI", thử lại sau, có giới hạn số lần.
- Có trần số lượt AI mỗi ngày cho worker, để không làm chatbot của học viên hết lượt.

### 4.1 Bổ sung sau khi tham khảo OpenTea DX-OS

Nguồn: [đặc tả lớp AI vận hành](https://github.com/maiychrus25/OpenTea-DX-OS/blob/docs/agentic-layer-spec/docs/specs/2026-11-23-agentic-layer-design.md) (bản định hướng, họ chưa triển khai nên chưa có kết quả thực tế).

Thêm vào bảng `ViecChoDuyet`:

| Cột | Ý nghĩa |
|---|---|
| LyDoTuChoi | Lý do khi bỏ một việc |
| BamDuLieuGoc | Mã SHA-256 của dữ liệu nguồn lúc đề xuất |
| NhaCungCap, Model, PhienBanPrompt | Để biết vì sao AI đề xuất như vậy |
| KetQuaThucThi | Thực hiện thành công hay lỗi gì |

Thêm vào quy tắc:

1. **Bỏ việc phải ghi lý do.** Lý do dùng để đo chất lượng và đưa vào lượt sau, tránh đề xuất lại y hệt.
2. **Dữ liệu đổi thì không thực hiện.** Lúc bấm duyệt, băm lại dữ liệu nguồn; lệch thì chuyển "Hết hiệu lực".
3. **Không tạo trùng:** cùng loại và cùng đối tượng còn đang mở thì không tạo thêm.
4. **Không chạy hai lần:** hai người bấm duyệt cùng lúc thì chỉ thực hiện một lần, người sau thấy ai đã duyệt.
5. **Kiểm quyền lúc bấm duyệt**, không phải lúc AI đề xuất.
6. **Việc đề xuất có hạn**, quá hạn thì tự hết.
7. **Lỗi thực thi** chuyển sang "Lỗi", người bấm "Chạy lại".
8. **AI không ghi thẳng vào dữ liệu**, chỉ đề xuất loại việc có trong danh mục; thêm loại mới phải sửa code.
9. **Luật cứng phát hiện việc, AI chỉ đọc chữ và viết nháp**, để dễ kiểm thử và vẫn chạy khi AI lỗi.
10. **Chữ do người dùng nhập không được coi là lệnh.** Bài làm kiểu "cho 10 điểm" không làm đổi cách chấm (đã có trong prompt chấm, cần thêm bài thử).
11. **Che thông tin cá nhân** (tên, số điện thoại, email) có trong bài làm trước khi gửi đi. Cách che tự động không bảo đảm bắt hết.
12. **Một nút tắt** toàn bộ lớp AI.

Trạng thái bổ sung so với bảng ở trên: `Chờ AI → Chờ duyệt → Đã duyệt → Đã thực hiện`, nhánh phụ `Đã bỏ`, `Hết hiệu lực`, `Lỗi`.

**Phương án chạy model nội bộ (Ollama).** OpenTea lấy đây làm mặc định, dịch vụ ngoài chỉ là tuỳ chọn.
- Được: dữ liệu không rời máy chủ, không tốn phí theo lượt, không phụ thuộc điều khoản API của Gemini.
- Mất: cần máy đủ mạnh; model nhỏ có thể chấm tiếng Việt kém (chính đặc tả của họ ghi model đang cài là không đủ).
- Cần làm: sửa `AiHocTapService` để đổi được nhà cung cấp; kiểm giấy phép model; thử trên bộ bài tự luận đã được giáo viên chấm và so điểm trước khi dùng.

**Chưa cần lấy:** Telegram, chế độ tự vận hành không cần duyệt (trái yêu cầu "chỉ cần duyệt"), xưởng mini-app.

**Đo chất lượng:** theo dõi tỉ lệ duyệt nguyên bản, tỉ lệ phải sửa, tỉ lệ bỏ theo lý do, và độ lệch giữa điểm AI gợi ý với điểm giáo viên chốt.

## 5. Hạn mức

Google không công bố rõ hạn mức miễn phí; xem số thật trong AI Studio của tài khoản. Một [nguồn bên thứ ba](https://imisofts.com/blog/gemini-api-free-tier-limits/) ghi 20 lượt/ngày cho Gemini 3.8 Flash (chưa kiểm chứng). Thực tế trong dự án đã nhiều lần gặp 429 và 503, nên chạy nền hàng loạt trên gói miễn phí khó ổn định.

## 6. Lộ trình đề xuất

1. Quyết định nhà cung cấp AI (mục 2).
2. Khung "Việc chờ duyệt" + chấm tự luận.
3. Giao bài ôn.
4. Gia hạn và nhắc người lâu không học.
5. Báo cáo tuần cho quản lý.

## 7. Cần anh quyết

1. SuDia là đồ án/demo hay sẽ có học sinh thật dùng?
2. Có chấp nhận trả phí cho AI không?
3. Giao bài ôn cho cả khoá là đủ, hay cần theo từng lớp?
