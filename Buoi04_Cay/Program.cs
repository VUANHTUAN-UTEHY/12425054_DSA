using System;
using System.Collections.Generic;

class Program
{
    class Node
    {
        public int GiaTri;
        public Node? Trai;
        public Node? Phai;

        public Node(int giaTri)
        {
            GiaTri = giaTri;
            Trai = null;
            Phai = null;
        }
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Xây dựng một cây nhị phân mẫu:
        //         10
        //        /  \
        //       5    15
        //      / \     \
        //     2   8     20
        Node? root = TaoCayMau();

        Console.WriteLine("=== Bài 1 ===");
        Bai1(root);

        Console.WriteLine("\n=== Bài 2 ===");
        Bai2(root);

        Console.WriteLine("\n=== Bài 3 ===");
        Bai3(root);

        Console.WriteLine("\n=== Bài 4 ===");
        Bai4(root);

        Console.WriteLine("\n=== Bài 5 ===");
        Bai5(root);

        Console.WriteLine("\n=== Bài 6 ===");
        Bai6(root);

        Console.WriteLine("\n=== Bài 7 ===");
        Bai7(root);

        Console.WriteLine("\n=== Bài 8 ===");
        Bai8(root);
    }

    static Node TaoCayMau()
    {
        Node root = new Node(10);
        root.Trai = new Node(5);
        root.Phai = new Node(15);
        root.Trai.Trai = new Node(2);
        root.Trai.Phai = new Node(8);
        root.Phai.Phai = new Node(20);
        return root;
    }

    static Node? TimNut(Node? root, int giaTri)
    {
        if (root == null) return null;
        if (root.GiaTri == giaTri) return root;

        Node? trai = TimNut(root.Trai, giaTri);
        if (trai != null) return trai;
        return TimNut(root.Phai, giaTri);
    }

    // =========================================================
    // BÀI 1: Đếm số nút trên cây nhị phân
    // =========================================================
    static void Bai1(Node? root)
    {
        Console.WriteLine($"Tổng số nút trên cây: {DemSoNut(root)}");
    }

    static int DemSoNut(Node? root)
    {
        if (root == null) return 0;
        return 1 + DemSoNut(root.Trai) + DemSoNut(root.Phai);
    }

    // =========================================================
    // BÀI 2: Tính tổng giá trị các nút trên cây nhị phân
    // =========================================================
    static void Bai2(Node? root)
    {
        Console.WriteLine($"Tổng giá trị các nút trên cây: {TongGiaTriCay(root)}");
    }

    static int TongGiaTriCay(Node? root)
    {
        if (root == null) return 0;
        return root.GiaTri + TongGiaTriCay(root.Trai) + TongGiaTriCay(root.Phai);
    }

    // =========================================================
    // BÀI 3: Hiển thị giá trị các nút trên cây nhị phân
    // =========================================================
    static void Bai3(Node? root)
    {
        Console.Write("Các nút trên cây: ");
        HienThiCacNut(root);
        Console.WriteLine();
    }

    static void HienThiCacNut(Node? root)
    {
        if (root == null) return;
        Console.Write(root.GiaTri + " ");
        HienThiCacNut(root.Trai);
        HienThiCacNut(root.Phai);
    }

    // =========================================================
    // BÀI 4: Hiển thị giá trị các nút có giá trị chẵn trên cây nhị phân
    // =========================================================
    static void Bai4(Node? root)
    {
        Console.Write("Các nút có giá trị chẵn: ");
        HienThiNutChan(root);
        Console.WriteLine();
    }

    static void HienThiNutChan(Node? root)
    {
        if (root == null) return;
        if (root.GiaTri % 2 == 0)
            Console.Write(root.GiaTri + " ");
        HienThiNutChan(root.Trai);
        HienThiNutChan(root.Phai);
    }

    // =========================================================
    // BÀI 5: Đếm số nút có giá trị chẵn trên cây nhị phân
    // =========================================================
    static void Bai5(Node? root)
    {
        Console.WriteLine($"Số lượng nút có giá trị chẵn: {DemNutChan(root)}");
    }

    static int DemNutChan(Node? root)
    {
        if (root == null) return 0;
        int dem = (root.GiaTri % 2 == 0) ? 1 : 0;
        return dem + DemNutChan(root.Trai) + DemNutChan(root.Phai);
    }

    // =========================================================
    // BÀI 6: Đếm số con của một nút trên cây nhị phân
    // =========================================================
    static void Bai6(Node? root)
    {
        int[] nutKiemTra = { 10, 5, 15, 2 };
        foreach (int val in nutKiemTra)
        {
            Node? nut = TimNut(root, val);
            if (nut != null)
                Console.WriteLine($"Nút {val} có {DemSoConCuaNut(nut)} nút con trực tiếp");
        }
    }

    static int DemSoConCuaNut(Node nut)
    {
        int soCon = 0;
        if (nut.Trai != null) soCon++;
        if (nut.Phai != null) soCon++;
        return soCon;
    }

    // =========================================================
    // BÀI 7: Hiển thị giá trị các nút trên cây con trái của cây nhị phân
    // =========================================================
    static void Bai7(Node? root)
    {
        Console.Write("Các nút trên cây con trái: ");
        if (root == null || root.Trai == null)
        {
            Console.WriteLine("(Không có)");
            return;
        }
        HienThiCacNut(root.Trai);
        Console.WriteLine();
    }

    // =========================================================
    // BÀI 8: Duyệt cây nhị phân theo các thứ tự (NLR, LNR, LRN)
    // =========================================================
    static void Bai8(Node? root)
    {
        Console.Write("Duyệt trước (Pre-order / NLR): ");
        DuyetTruoc(root);
        Console.WriteLine();

        Console.Write("Duyệt giữa (In-order / LNR): ");
        DuyetGiua(root);
        Console.WriteLine();

        Console.Write("Duyệt sau (Post-order / LRN): ");
        DuyetSau(root);
        Console.WriteLine();
    }

    static void DuyetTruoc(Node? root) // Nút -> Trái -> Phải
    {
        if (root == null) return;
        Console.Write(root.GiaTri + " ");
        DuyetTruoc(root.Trai);
        DuyetTruoc(root.Phai);
    }

    static void DuyetGiua(Node? root) // Trái -> Nút -> Phải
    {
        if (root == null) return;
        DuyetGiua(root.Trai);
        Console.Write(root.GiaTri + " ");
        DuyetGiua(root.Phai);
    }

    static void DuyetSau(Node? root) // Trái -> Phải -> Nút
    {
        if (root == null) return;
        DuyetSau(root.Trai);
        DuyetSau(root.Phai);
        Console.Write(root.GiaTri + " ");
    }
}