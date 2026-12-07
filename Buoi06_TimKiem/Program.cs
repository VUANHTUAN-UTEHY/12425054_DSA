using System;
using System.Collections.Generic;

class Program
{
    // Cấu trúc cho Bài 1: Danh bạ điện thoại
    struct NguoiDung
    {
        public string Ten;
        public string SoDienThoai;
    }

    // Cấu trúc cho Bài 2: Sinh viên & Nút Cây nhị phân tìm kiếm (BST)
    struct SinhVien
    {
        public string MaSV;
        public string TenSV;
        public double DiemTB;
    }

    class BSTNode
    {
        public SinhVien Data;
        public BSTNode? Left;
        public BSTNode? Right;

        public BSTNode(SinhVien sv)
        {
            Data = sv;
            Left = null;
            Right = null;
        }
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== Bài 1 ===");
        Bai1();

        Console.WriteLine("\n=== Bài 2 ===");
        Bai2();
    }

    // =========================================================
    // BÀI 1: Quản lý danh bạ (Tìm tuần tự, Tìm nhị phân, Sắp xếp, Thêm/Xóa)
    // =========================================================
    static void Bai1()
    {
        List<NguoiDung> danhBa = new List<NguoiDung>
        {
            new NguoiDung { Ten = "Nguyễn Văn An", SoDienThoai = "0901234567" },
            new NguoiDung { Ten = "Trần Thị Bình", SoDienThoai = "0912345678" },
            new NguoiDung { Ten = "Lê Hoàng Cường", SoDienThoai = "0987654321" },
            new NguoiDung { Ten = "Phạm Minh Dung", SoDienThoai = "0934567890" }
        };

        Console.WriteLine("Danh bạ ban đầu:");
        HienThiDanhBa(danhBa);

        // 1. Tìm kiếm tuần tự theo số điện thoại hoặc tên
        string sdtCanTim = "0987654321";
        int vtTuanTu = TimKiemTuanTu(danhBa, sdtCanTim);
        Console.WriteLine(vtTuanTu != -1
            ? $"\nTìm tuần tự \"{sdtCanTim}\": Thấy {danhBa[vtTuanTu].Ten} - {danhBa[vtTuanTu].SoDienThoai}"
            : $"\nTìm tuần tự \"{sdtCanTim}\": Không tìm thấy");

        // 2. Thêm người dùng mới
        ThemNguoiDung(danhBa, new NguoiDung { Ten = "Đỗ Gia Huy", SoDienThoai = "0977888999" });
        Console.WriteLine("\nSau khi thêm Đỗ Gia Huy:");
        HienThiDanhBa(danhBa);

        // 3. Sắp xếp danh sách theo tên để chuẩn bị tìm kiếm nhị phân
        SapXepTheoTen(danhBa);
        Console.WriteLine("\nSau khi sắp xếp theo tên:");
        HienThiDanhBa(danhBa);

        // 4. Tìm kiếm nhị phân theo tên
        string tenCanTim = "Lê Hoàng Cường";
        int vtNhiPhan = TimKiemNhiPhanTheoTen(danhBa, tenCanTim);
        Console.WriteLine(vtNhiPhan != -1
            ? $"\nTìm nhị phân \"{tenCanTim}\": Thấy tại vị trí {vtNhiPhan} ({danhBa[vtNhiPhan].SoDienThoai})"
            : $"\nTìm nhị phân \"{tenCanTim}\": Không tìm thấy");

        // 5. Xóa người dùng khỏi danh bạ
        XoaNguoiDungTheoTen(danhBa, "Trần Thị Bình");
        Console.WriteLine("\nSau khi xóa Trần Thị Bình:");
        HienThiDanhBa(danhBa);
    }

    static void HienThiDanhBa(List<NguoiDung> danhBa)
    {
        for (int i = 0; i < danhBa.Count; i++)
        {
            Console.WriteLine($"- {danhBa[i].Ten} | SĐT: {danhBa[i].SoDienThoai}");
        }
    }

    static int TimKiemTuanTu(List<NguoiDung> danhBa, string tuKhoa)
    {
        for (int i = 0; i < danhBa.Count; i++)
        {
            if (danhBa[i].SoDienThoai == tuKhoa ||
                string.Equals(danhBa[i].Ten, tuKhoa, StringComparison.CurrentCultureIgnoreCase))
            {
                return i;
            }
        }
        return -1;
    }

    static void SapXepTheoTen(List<NguoiDung> danhBa)
    {
        for (int i = 0; i < danhBa.Count - 1; i++)
        {
            for (int j = i + 1; j < danhBa.Count; j++)
            {
                if (string.Compare(danhBa[i].Ten, danhBa[j].Ten, StringComparison.CurrentCultureIgnoreCase) > 0)
                {
                    NguoiDung tam = danhBa[i];
                    danhBa[i] = danhBa[j];
                    danhBa[j] = tam;
                }
            }
        }
    }

    static int TimKiemNhiPhanTheoTen(List<NguoiDung> danhBa, string tenCanTim)
    {
        int left = 0;
        int right = danhBa.Count - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            int cmp = string.Compare(danhBa[mid].Ten, tenCanTim, StringComparison.CurrentCultureIgnoreCase);

            if (cmp == 0)
                return mid;
            else if (cmp < 0)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return -1;
    }

    static void ThemNguoiDung(List<NguoiDung> danhBa, NguoiDung nd)
    {
        danhBa.Add(nd);
    }

    static bool XoaNguoiDungTheoTen(List<NguoiDung> danhBa, string tenCanXoa)
    {
        for (int i = 0; i < danhBa.Count; i++)
        {
            if (string.Equals(danhBa[i].Ten, tenCanXoa, StringComparison.CurrentCultureIgnoreCase))
            {
                danhBa.RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    // =========================================================
    // BÀI 2: Quản lý danh sách sinh viên bằng Cây nhị phân tìm kiếm (BST)
    // Khóa (key) là Mã sinh viên (MaSV)
    // =========================================================
    static void Bai2()
    {
        BSTNode? root = null;

        // 1. Thêm sinh viên vào cây BST
        root = ChenSinhVienBST(root, new SinhVien { MaSV = "SV03", TenSV = "Lê Thị Chi", DiemTB = 7.8 });
        root = ChenSinhVienBST(root, new SinhVien { MaSV = "SV01", TenSV = "Trần Minh Anh", DiemTB = 8.4 });
        root = ChenSinhVienBST(root, new SinhVien { MaSV = "SV05", TenSV = "Vũ Hoàng Nam", DiemTB = 9.1 });
        root = ChenSinhVienBST(root, new SinhVien { MaSV = "SV02", TenSV = "Nguyễn Hoàng Bảo", DiemTB = 8.9 });
        root = ChenSinhVienBST(root, new SinhVien { MaSV = "SV04", TenSV = "Phạm Đức Dũng", DiemTB = 7.2 });

        // 2. Hiển thị danh sách sinh viên tăng dần theo mã sinh viên (Duyệt giữa LNR)
        Console.WriteLine("Danh sách sinh viên (tăng dần theo Mã SV):");
        DuyetGiuaBST(root);

        // 3. Tìm kiếm sinh viên theo mã sinh viên
        string maCanTim = "SV02";
        BSTNode? kqTim = TimKiemBST(root, maCanTim);
        Console.WriteLine(kqTim != null
            ? $"\nTìm thấy {maCanTim}: {kqTim.Data.TenSV} | ĐTB: {kqTim.Data.DiemTB:F2}"
            : $"\nKhông tìm thấy sinh viên có mã {maCanTim}");

        // 4. Xóa sinh viên khỏi cây theo mã sinh viên (vẫn giữ tính chất BST)
        string maCanXoa = "SV03";
        root = XoaSinhVienBST(root, maCanXoa);
        Console.WriteLine($"\nDanh sách sinh viên sau khi xóa {maCanXoa}:");
        DuyetGiuaBST(root);
    }

    static BSTNode ChenSinhVienBST(BSTNode? root, SinhVien sv)
    {
        if (root == null)
            return new BSTNode(sv);

        int cmp = string.Compare(sv.MaSV, root.Data.MaSV, StringComparison.OrdinalIgnoreCase);
        if (cmp < 0)
            root.Left = ChenSinhVienBST(root.Left, sv);
        else if (cmp > 0)
            root.Right = ChenSinhVienBST(root.Right, sv);
        else
            root.Data = sv; // Cập nhật nếu trùng mã SV

        return root;
    }

    static BSTNode? TimKiemBST(BSTNode? root, string maSV)
    {
        if (root == null)
            return null;

        int cmp = string.Compare(maSV, root.Data.MaSV, StringComparison.OrdinalIgnoreCase);
        if (cmp == 0)
            return root;
        if (cmp < 0)
            return TimKiemBST(root.Left, maSV);
        return TimKiemBST(root.Right, maSV);
    }

    static BSTNode? XoaSinhVienBST(BSTNode? root, string maSV)
    {
        if (root == null)
            return null;

        int cmp = string.Compare(maSV, root.Data.MaSV, StringComparison.OrdinalIgnoreCase);
        if (cmp < 0)
        {
            root.Left = XoaSinhVienBST(root.Left, maSV);
        }
        else if (cmp > 0)
        {
            root.Right = XoaSinhVienBST(root.Right, maSV);
        }
        else
        {
            // Trường hợp 1 & 2: Nút lá hoặc chỉ có 1 nhánh con
            if (root.Left == null)
                return root.Right;
            if (root.Right == null)
                return root.Left;

            // Trường hợp 3: Có đủ 2 con -> lấy nút nhỏ nhất bên nhánh phải thay thế
            BSTNode nutTheMang = TimNhoNhatBST(root.Right);
            root.Data = nutTheMang.Data;
            root.Right = XoaSinhVienBST(root.Right, nutTheMang.Data.MaSV);
        }

        return root;
    }

    static BSTNode TimNhoNhatBST(BSTNode node)
    {
        BSTNode current = node;
        while (current.Left != null)
        {
            current = current.Left;
        }
        return current;
    }

    static void DuyetGiuaBST(BSTNode? root)
    {
        if (root == null) return;
        DuyetGiuaBST(root.Left);
        Console.WriteLine($"- {root.Data.MaSV} | {root.Data.TenSV} | ĐTB: {root.Data.DiemTB:F2}");
        DuyetGiuaBST(root.Right);
    }
}