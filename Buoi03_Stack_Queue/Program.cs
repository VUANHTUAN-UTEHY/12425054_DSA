using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== Bài 1 ===");
        Bai1();

        Console.WriteLine("\n=== Bài 2 ===");
        Bai2();

        Console.WriteLine("\n=== Bài 3 ===");
        Bai3();

        Console.WriteLine("\n=== Bài 4 ===");
        Bai4();

        Console.WriteLine("\n=== Bài 5 ===");
        Bai5();
    }

    // =========================================================
    // BÀI 1: Kiểm tra tính đúng đắn của biểu thức toán học (Stack)
    // =========================================================
    static void Bai1()
    {
        string[] bieuthucMau =
        {
            "{[()()]}",
            "([)]",
            "((3 + 4) * [5 - {2 + 1}])",
            "((a + b]"
        };

        foreach (string expr in bieuthucMau)
        {
            bool hopLe = KiemTraNgoacHopLe(expr);
            Console.WriteLine($"Biểu thức \"{expr}\" -> {(hopLe ? "Hợp lệ" : "Không hợp lệ")}");
        }
    }

    static bool KiemTraNgoacHopLe(string expr)
    {
        Stack<char> stack = new Stack<char>();

        foreach (char c in expr)
        {
            if (c == '(' || c == '[' || c == '{')
            {
                stack.Push(c);
            }
            else if (c == ')' || c == ']' || c == '}')
            {
                if (stack.Count == 0)
                    return false;

                char top = stack.Pop();
                if ((c == ')' && top != '(') ||
                    (c == ']' && top != '[') ||
                    (c == '}' && top != '{'))
                {
                    return false;
                }
            }
        }

        return stack.Count == 0;
    }

    // =========================================================
    // BÀI 2: Mô phỏng lịch sử trình duyệt web (2 Stack: Back & Forward)
    // =========================================================
    static void Bai2()
    {
        Stack<string> backStack = new Stack<string>();
        Stack<string> forwardStack = new Stack<string>();
        string trangHienTai = "home.vn";

        Console.WriteLine($"Mở trang ban đầu: {trangHienTai}");

        trangHienTai = TruyenTrangMoi(trangHienTai, "news.vn", backStack, forwardStack);
        trangHienTai = TruyenTrangMoi(trangHienTai, "tech.vn/c-sharp", backStack, forwardStack);
        trangHienTai = NhanBack(trangHienTai, backStack, forwardStack);
        trangHienTai = NhanBack(trangHienTai, backStack, forwardStack);
        trangHienTai = NhanForward(trangHienTai, backStack, forwardStack);
        trangHienTai = TruyenTrangMoi(trangHienTai, "docs.vn/dsa", backStack, forwardStack);
    }

    static string TruyenTrangMoi(string hienTai, string trangMoi, Stack<string> backStack, Stack<string> forwardStack)
    {
        backStack.Push(hienTai);
        forwardStack.Clear();
        Console.WriteLine($"Truy cập \"{trangMoi}\" (Back lưu \"{hienTai}\", xóa Forward)");
        return trangMoi;
    }

    static string NhanBack(string hienTai, Stack<string> backStack, Stack<string> forwardStack)
    {
        if (backStack.Count == 0)
        {
            Console.WriteLine("Không thể Back (Back rỗng).");
            return hienTai;
        }

        forwardStack.Push(hienTai);
        string trangTruoc = backStack.Pop();
        Console.WriteLine($"Nhấn Back -> Đang xem: \"{trangTruoc}\"");
        return trangTruoc;
    }

    static string NhanForward(string hienTai, Stack<string> backStack, Stack<string> forwardStack)
    {
        if (forwardStack.Count == 0)
        {
            Console.WriteLine("Không thể Forward (Forward rỗng).");
            return hienTai;
        }

        backStack.Push(hienTai);
        string trangSau = forwardStack.Pop();
        Console.WriteLine($"Nhấn Forward -> Đang xem: \"{trangSau}\"");
        return trangSau;
    }

    // =========================================================
    // BÀI 3: Mô phỏng quá trình thực thi chương trình (Function Call Stack)
    // =========================================================
    static void Bai3()
    {
        Stack<string> callStack = new Stack<string>();

        GoiHam(callStack, "Main()", "Dòng 1");
        GoiHam(callStack, "TinhTong(5)", "Dòng 12");
        GoiHam(callStack, "CongHaiSo(5, 4)", "Dòng 25");
        TraVeHam(callStack, "9");
        TraVeHam(callStack, "14");
        TraVeHam(callStack, "0 (Kết thúc chương trình)");
    }

    static void GoiHam(Stack<string> callStack, string tenHam, string diaChiTraVe)
    {
        string frame = $"{tenHam} [trả về: {diaChiTraVe}]";
        callStack.Push(frame);
        Console.WriteLine($"Gọi hàm -> Push: {frame} | Đang hoạt động: {callStack.Count} khung");
    }

    static void TraVeHam(Stack<string> callStack, string giaTriTraVe)
    {
        if (callStack.Count == 0)
        {
            Console.WriteLine("Call Stack rỗng.");
            return;
        }

        string frame = callStack.Pop();
        Console.WriteLine($"Trả về ({giaTriTraVe}) -> Pop: {frame}");
    }

    // =========================================================
    // BÀI 4: Mô phỏng hệ thống in ấn (Queue - FIFO)
    // =========================================================
    static void Bai4()
    {
        Queue<string> hangDoiIn = new Queue<string>();

        ThemYeuCauIn(hangDoiIn, "Tài liệu #1 (BaoCao.docx - 3 trang)");
        ThemYeuCauIn(hangDoiIn, "Tài liệu #2 (Slide_DSA.pptx - 12 trang)");
        ThemYeuCauIn(hangDoiIn, "Tài liệu #3 (HoaDon.pdf - 1 trang)");

        XuLyYeuCauIn(hangDoiIn);
        XuLyYeuCauIn(hangDoiIn);

        ThemYeuCauIn(hangDoiIn, "Tài liệu #4 (DanhSach.xlsx - 2 trang)");
        XuLyYeuCauIn(hangDoiIn);
        XuLyYeuCauIn(hangDoiIn);
    }

    static void ThemYeuCauIn(Queue<string> q, string taiLieu)
    {
        q.Enqueue(taiLieu);
        Console.WriteLine($"Enqueue -> Vào hàng đợi in: {taiLieu}");
    }

    static void XuLyYeuCauIn(Queue<string> q)
    {
        if (q.Count == 0)
        {
            Console.WriteLine("Hàng đợi in đang trống.");
            return;
        }

        string taiLieu = q.Dequeue();
        Console.WriteLine($"Dequeue -> Đang in: {taiLieu}");
    }

    // =========================================================
    // BÀI 5: Mô phỏng đường truyền dữ liệu (Queue - FIFO)
    // =========================================================
    static void Bai5()
    {
        Queue<string> duongTruyen = new Queue<string>();

        GuiGoiTin(duongTruyen, "Packet#01 [SYN]");
        GuiGoiTin(duongTruyen, "Packet#02 [DATA: Hello]");
        GuiGoiTin(duongTruyen, "Packet#03 [DATA: DSA]");

        NhanVaXuLyGoiTin(duongTruyen);
        NhanVaXuLyGoiTin(duongTruyen);

        GuiGoiTin(duongTruyen, "Packet#04 [FIN]");
        NhanVaXuLyGoiTin(duongTruyen);
        NhanVaXuLyGoiTin(duongTruyen);
    }

    static void GuiGoiTin(Queue<string> q, string goiTin)
    {
        q.Enqueue(goiTin);
        Console.WriteLine($"Gửi vào đường truyền (Enqueue): {goiTin}");
    }

    static void NhanVaXuLyGoiTin(Queue<string> q)
    {
        if (q.Count == 0)
        {
            Console.WriteLine("Đường truyền không còn gói tin nào.");
            return;
        }

        string goiTin = q.Dequeue();
        Console.WriteLine($"Xử lý gói tin (Dequeue): {goiTin}");
    }
}