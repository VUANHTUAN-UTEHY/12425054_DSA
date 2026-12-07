using System;

class Program
{
    struct SinhVien
    {
        public string MaSV;
        public string HoTen;
        public double Diem1;
        public double Diem2;
        public double Diem3;

        public double DiemTrungBinh()
        {
            return (Diem1 + Diem2 + Diem3) / 3.0;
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

    static SinhVien[] TaoDanhSachSinhVienMau()
    {
        return new SinhVien[]
        {
            new SinhVien { MaSV = "SV01", HoTen = "Trần Minh Anh", Diem1 = 7.5, Diem2 = 8.0, Diem3 = 7.0 },
            new SinhVien { MaSV = "SV02", HoTen = "Nguyễn Hoàng Bảo", Diem1 = 9.0, Diem2 = 8.5, Diem3 = 9.5 },
            new SinhVien { MaSV = "SV03", HoTen = "Lê Thị Chi", Diem1 = 6.5, Diem2 = 7.0, Diem3 = 6.0 },
            new SinhVien { MaSV = "SV04", HoTen = "Phạm Đức Dũng", Diem1 = 8.0, Diem2 = 8.0, Diem3 = 8.5 }
        };
    }

    static void InDanhSachSinhVien(SinhVien[] ds)
    {
        for (int i = 0; i < ds.Length; i++)
        {
            Console.WriteLine($"{ds[i].MaSV} | {ds[i].HoTen} | ĐTB: {ds[i].DiemTrungBinh():F2}");
        }
    }

    // =========================================================
    // BÀI 1: Sắp xếp điểm trung bình của sinh viên từ cao xuống thấp
    // Dùng Selection Sort trên mảng sinh viên
    // =========================================================
    static void Bai1()
    {
        SinhVien[] ds = TaoDanhSachSinhVienMau();

        // Selection Sort: mỗi vòng chọn sinh viên có điểm trung bình cao nhất đưa lên đầu đoạn chưa sắp xếp
        for (int i = 0; i < ds.Length - 1; i++)
        {
            int viTriMax = i;
            for (int j = i + 1; j < ds.Length; j++)
            {
                if (ds[j].DiemTrungBinh() > ds[viTriMax].DiemTrungBinh())
                {
                    viTriMax = j;
                }
            }

            if (viTriMax != i)
            {
                SinhVien tam = ds[i];
                ds[i] = ds[viTriMax];
                ds[viTriMax] = tam;
            }
        }

        Console.WriteLine("Danh sách sinh viên sắp xếp theo điểm trung bình giảm dần:");
        InDanhSachSinhVien(ds);
    }

    // =========================================================
    // BÀI 2: Sắp xếp danh sách sinh viên theo họ tên (tăng dần A -> Z)
    // Dùng Bubble Sort kết hợp string.CompareTo
    // =========================================================
    static void Bai2()
    {
        SinhVien[] ds = TaoDanhSachSinhVienMau();

        // Bubble Sort: so sánh từng cặp liền kề bằng string.CompareTo
        for (int i = 0; i < ds.Length - 1; i++)
        {
            for (int j = 0; j < ds.Length - 1 - i; j++)
            {
                if (string.Compare(ds[j].HoTen, ds[j + 1].HoTen, StringComparison.CurrentCulture) > 0)
                {
                    SinhVien tam = ds[j];
                    ds[j] = ds[j + 1];
                    ds[j + 1] = tam;
                }
            }
        }

        Console.WriteLine("Danh sách sinh viên sắp xếp theo họ tên tăng dần:");
        InDanhSachSinhVien(ds);
    }
}