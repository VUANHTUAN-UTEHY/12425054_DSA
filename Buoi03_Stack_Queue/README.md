````markdown
# Buổi 03 – Ngăn xếp và Hàng đợi

Họ tên: VU ANH TUAN · MSV: 12425054

## Bài đã làm
Bài 1, 2, 3, 4, 5

## Cách chạy
```
dotnet run --project Buoi03_Stack_Queue
```

## Kết quả chạy
```
=== Bài 1 ===
Biểu thức "{[()()]}" -> Hợp lệ
Biểu thức "([)]" -> Không hợp lệ
Biểu thức "((3 + 4) * [5 - {2 + 1}])" -> Hợp lệ
Biểu thức "((a + b]" -> Không hợp lệ

=== Bài 2 ===
Mở trang ban đầu: home.vn
Truy cập "news.vn" (Back lưu "home.vn", xóa Forward)
Truy cập "tech.vn/c-sharp" (Back lưu "news.vn", xóa Forward)
Nhấn Back -> Đang xem: "news.vn"
Nhấn Back -> Đang xem: "home.vn"
Nhấn Forward -> Đang xem: "news.vn"
Truy cập "docs.vn/dsa" (Back lưu "news.vn", xóa Forward)

=== Bài 3 ===
Gọi hàm -> Push: Main() [trả về: Dòng 1] | Đang hoạt động: 1 khung
Gọi hàm -> Push: TinhTong(5) [trả về: Dòng 12] | Đang hoạt động: 2 khung
Gọi hàm -> Push: CongHaiSo(5, 4) [trả về: Dòng 25] | Đang hoạt động: 3 khung
Trả về (9) -> Pop: CongHaiSo(5, 4) [trả về: Dòng 25]
Trả về (14) -> Pop: TinhTong(5) [trả về: Dòng 12]
Trả về (0 (Kết thúc chương trình)) -> Pop: Main() [trả về: Dòng 1]

=== Bài 4 ===
Enqueue -> Vào hàng đợi in: Tài liệu #1 (BaoCao.docx - 3 trang)
Enqueue -> Vào hàng đợi in: Tài liệu #2 (Slide_DSA.pptx - 12 trang)
Enqueue -> Vào hàng đợi in: Tài liệu #3 (HoaDon.pdf - 1 trang)
Dequeue -> Đang in: Tài liệu #1 (BaoCao.docx - 3 trang)
Dequeue -> Đang in: Tài liệu #2 (Slide_DSA.pptx - 12 trang)
Enqueue -> Vào hàng đợi in: Tài liệu #4 (DanhSach.xlsx - 2 trang)
Dequeue -> Đang in: Tài liệu #3 (HoaDon.pdf - 1 trang)
Dequeue -> Đang in: Tài liệu #4 (DanhSach.xlsx - 2 trang)

=== Bài 5 ===
Gửi vào đường truyền (Enqueue): Packet#01 [SYN]
Gửi vào đường truyền (Enqueue): Packet#02 [DATA: Hello]
Gửi vào đường truyền (Enqueue): Packet#03 [DATA: DSA]
Xử lý gói tin (Dequeue): Packet#01 [SYN]
Xử lý gói tin (Dequeue): Packet#02 [DATA: Hello]
Gui vào đường truyền (Enqueue): Packet#04 [FIN]
Xử lý gói tin (Dequeue): Packet#03 [DATA: DSA]
Xử lý gói tin (Dequeue): Packet#04 [FIN]