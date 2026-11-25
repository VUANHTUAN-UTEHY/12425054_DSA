using System;
using System.Collections.Generic;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;   // để in được tiếng Việt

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

        Console.WriteLine("\n=== Bài 6 ===");
        Bai6();
    }
    // BÀI 1: THÁP HÀ NỘI
    static long ThapHaNoiDeQuy(int n)
    {
        if (n <= 1)
        {
            return 1;
        }
        return 2 * ThapHaNoiDeQuy(n - 1) + 1;
    }

    static long ThapHaNoiCongThuc(int n)
    {
        long ketQua = 1;
        for (int i = 0; i < n; i++)
        {
            ketQua *= 2;
        }
        return ketQua - 1;
    }

    static void Bai1()
    {
        int n = 25;
        Stopwatch sw = new Stopwatch();

        sw.Start();
        long buocDeQuy = ThapHaNoiDeQuy(n);
        sw.Stop();
        double msDeQuy = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        long buocCongThuc = ThapHaNoiCongThuc(n);
        sw.Stop();
        double msCongThuc = sw.Elapsed.TotalMilliseconds;

        Console.WriteLine($"n = {n}: T(1) = 1, T(n) = 2T(n-1) + 1 => T(n) = 2^n - 1.");
        Console.WriteLine($"Giải thuật 1 (Đệ quy O(2^n)): {buocDeQuy} bước | {msDeQuy:F4} ms");
        Console.WriteLine($"Giải thuật 2 (Công thức O(n) / O(1)): {buocCongThuc} bước | {msCongThuc:F4} ms");
    }
    // BÀI 2: TÌM KIẾM NHỊ PHÂN
    static int BinarySearchDeQuy(int[] arr, int left, int right, int target)
    {
        if (left > right)
        {
            return -1;
        }

        int mid = left + (right - left) / 2;
        if (arr[mid] == target)
        {
            return mid;
        }
        else if (arr[mid] > target)
        {
            return BinarySearchDeQuy(arr, left, mid - 1, target);
        }
        else
        {
            return BinarySearchDeQuy(arr, mid + 1, right, target);
        }
    }

    static int BinarySearchLap(int[] arr, int target)
    {
        int left = 0;
        int right = arr.Length - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            if (arr[mid] == target)
            {
                return mid;
            }
            else if (arr[mid] > target)
            {
                right = mid - 1;
            }
            else
            {
                left = mid + 1;
            }
        }
        return -1;
    }

    static void Bai2()
    {
        int n = 1000000;
        int[] arr = new int[n];
        for (int i = 0; i < n; i++)
        {
            arr[i] = i * 2;
        }
        int target = arr[n - 1];

        Stopwatch sw = new Stopwatch();
        sw.Start();
        int idx1 = BinarySearchDeQuy(arr, 0, arr.Length - 1, target);
        sw.Stop();
        double ms1 = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        int idx2 = BinarySearchLap(arr, target);
        sw.Stop();
        double ms2 = sw.Elapsed.TotalMilliseconds;

        Console.WriteLine($"Mảng đã sắp xếp n = {n}, tìm {target}:");
        Console.WriteLine($"Giải thuật 1 (Đệ quy O(log n)): vị trí {idx1} | {ms1:F4} ms");
        Console.WriteLine($"Giải thuật 2 (Vòng lặp O(log n), bộ nhớ O(1)): vị trí {idx2} | {ms2:F4} ms");
    }
    // BÀI 3: KIỂM TRA SỐ NGUYÊN TỐ
    static bool LaNguyenTo_GT1(int n)
    {
        if (n < 2)
        {
            return false;
        }
        for (int i = 2; i < n; i++)
        {
            if (n % i == 0)
            {
                return false;
            }
        }
        return true;
    }

    static bool LaNguyenTo_GT2(int n)
    {
        if (n < 2)
        {
            return false;
        }
        if (n == 2)
        {
            return true;
        }
        if (n % 2 == 0)
        {
            return false;
        }
        for (int i = 3; i * i <= n; i += 2)
        {
            if (n % i == 0)
            {
                return false;
            }
        }
        return true;
    }

    static void Bai3()
    {
        int n = 1000000007; // Số nguyên tố lớn
        Stopwatch sw = new Stopwatch();

        sw.Start();
        bool kq1 = LaNguyenTo_GT1(n);
        sw.Stop();
        double ms1 = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        bool kq2 = LaNguyenTo_GT2(n);
        sw.Stop();
        double ms2 = sw.Elapsed.TotalMilliseconds;

        Console.WriteLine($"Kiểm tra n = {n}:");
        Console.WriteLine($"Giải thuật 1 (Duyệt 2..n-1, O(n)): {kq1} | {ms1:F4} ms");
        Console.WriteLine($"Giải thuật 2 (Duyệt lẻ tới sqrt(n), O(sqrt(n))): {kq2} | {ms2:F4} ms");
    }

    // BÀI 4: LIỆT KÊ SỐ HOÀN HẢO NHỎ HƠN N
    static bool LaSoHoanHao_GT1(int x)
    {
        if (x <= 1)
        {
            return false;
        }
        int tongUoc = 0;
        for (int i = 1; i < x; i++)
        {
            if (x % i == 0)
            {
                tongUoc += i;
            }
        }
        return tongUoc == x;
    }

    static bool LaSoHoanHao_GT2(int x)
    {
        if (x <= 1)
        {
            return false;
        }
        int tongUoc = 1;
        for (int i = 2; i * i <= x; i++)
        {
            if (x % i == 0)
            {
                tongUoc += i;
                int uocDoi = x / i;
                if (uocDoi != i)
                {
                    tongUoc += uocDoi;
                }
            }
        }
        return tongUoc == x;
    }

    static List<int> LietKeSoHoanHao(int gioiHanN, int loaiGiaiThuat)
    {
        List<int> ds = new List<int>();
        for (int x = 2; x < gioiHanN; x++)
        {
            bool laHoanHao = false;
            if (loaiGiaiThuat == 1)
            {
                laHoanHao = LaSoHoanHao_GT1(x);
            }
            else
            {
                laHoanHao = LaSoHoanHao_GT2(x);
            }

            if (laHoanHao)
            {
                ds.Add(x);
            }
        }
        return ds;
    }

    static void Bai4()
    {
        int n = 20000;
        Stopwatch sw = new Stopwatch();

        sw.Start();
        List<int> ds1 = LietKeSoHoanHao(n, 1);
        sw.Stop();
        double ms1 = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        List<int> ds2 = LietKeSoHoanHao(n, 2);
        sw.Stop();
        double ms2 = sw.Elapsed.TotalMilliseconds;

        Console.WriteLine($"Số hoàn hảo < {n}: {string.Join(", ", ds2)}");
        Console.WriteLine($"Giải thuật 1 (Duyệt tới x-1, O(N^2)): {ms1:F4} ms");
        Console.WriteLine($"Giải thuật 2 (Duyệt tới sqrt(x), O(N*sqrt(N))): {ms2:F4} ms");
    }

    // BÀI 5: TÌM SỐ FIBONACCI THỨ N
    static long FibDeQuy(int n)
    {
        if (n == 0)
        {
            return 0;
        }
        if (n == 1)
        {
            return 1;
        }
        return FibDeQuy(n - 1) + FibDeQuy(n - 2);
    }

    static long FibLap(int n)
    {
        if (n == 0)
        {
            return 0;
        }
        if (n == 1)
        {
            return 1;
        }

        long f0 = 0;
        long f1 = 1;
        long fn = 0;
        for (int i = 2; i <= n; i++)
        {
            fn = f0 + f1;
            f0 = f1;
            f1 = fn;
        }
        return fn;
    }

    static void Bai5()
    {
        int nDeQuy = 35; // Tránh chờ quá lâu với đệ quy thuần
        int nLap = 50;

        Stopwatch sw = new Stopwatch();
        sw.Start();
        long kqDeQuy = FibDeQuy(nDeQuy);
        sw.Stop();
        double msDeQuy = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        long kqLap = FibLap(nLap);
        sw.Stop();
        double msLap = sw.Elapsed.TotalMilliseconds;

        Console.WriteLine($"Giải thuật 1 (Đệ quy trực tiếp O(2^n)) với n = {nDeQuy}: F({nDeQuy}) = {kqDeQuy} | {msDeQuy:F4} ms");
        Console.WriteLine($"Giải thuật 2 (Lặp/DP O(n)) với n = {nLap}: F({nLap}) = {kqLap} | {msLap:F4} ms");
    }
    // BÀI 6: SẮP XẾP DÃY N SỐ THỰC TĂNG DẦN
    static double[] SaoChepMang(double[] source)
    {
        double[] copy = new double[source.Length];
        for (int i = 0; i < source.Length; i++)
        {
            copy[i] = source[i];
        }
        return copy;
    }

    static void SelectionSort(double[] arr)
    {
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            int minIdx = i;
            for (int j = i + 1; j < n; j++)
            {
                if (arr[j] < arr[minIdx])
                {
                    minIdx = j;
                }
            }
            if (minIdx != i)
            {
                double temp = arr[i];
                arr[i] = arr[minIdx];
                arr[minIdx] = temp;
            }
        }
    }

    static void MergeSort(double[] arr, int left, int right)
    {
        if (left >= right)
        {
            return;
        }

        int mid = left + (right - left) / 2;
        MergeSort(arr, left, mid);
        MergeSort(arr, mid + 1, right);
        Merge(arr, left, mid, right);
    }

    static void Merge(double[] arr, int left, int mid, int right)
    {
        int n1 = mid - left + 1;
        int n2 = right - mid;

        double[] L = new double[n1];
        double[] R = new double[n2];

        for (int i = 0; i < n1; i++)
        {
            L[i] = arr[left + i];
        }
        for (int j = 0; j < n2; j++)
        {
            R[j] = arr[mid + 1 + j];
        }

        int idxL = 0;
        int idxR = 0;
        int idxK = left;

        while (idxL < n1 && idxR < n2)
        {
            if (L[idxL] <= R[idxR])
            {
                arr[idxK] = L[idxL];
                idxL++;
            }
            else
            {
                arr[idxK] = R[idxR];
                idxR++;
            }
            idxK++;
        }

        while (idxL < n1)
        {
            arr[idxK] = L[idxL];
            idxL++;
            idxK++;
        }

        while (idxR < n2)
        {
            arr[idxK] = R[idxR];
            idxR++;
            idxK++;
        }
    }

    static void Bai6()
    {
        int n = 5000;
        Random rand = new Random(42);
        double[] goc = new double[n];
        for (int i = 0; i < n; i++)
        {
            goc[i] = rand.NextDouble() * 1000.0;
        }

        double[] arrSel = SaoChepMang(goc);
        double[] arrMerge = SaoChepMang(goc);

        Stopwatch sw = new Stopwatch();
        sw.Start();
        SelectionSort(arrSel);
        sw.Stop();
        double msSel = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        MergeSort(arrMerge, 0, arrMerge.Length - 1);
        sw.Stop();
        double msMerge = sw.Elapsed.TotalMilliseconds;

        Console.WriteLine($"Sắp xếp {n} số thực tăng dần:");
        Console.WriteLine($"Giải thuật 1 (Selection Sort O(n^2)): {msSel:F4} ms | 5 số đầu: {arrSel[0]:F2}, {arrSel[1]:F2}, {arrSel[2]:F2}, {arrSel[3]:F2}, {arrSel[4]:F2}");
        Console.WriteLine($"Giải thuật 2 (Merge Sort O(n log n)): {msMerge:F4} ms | 5 số đầu: {arrMerge[0]:F2}, {arrMerge[1]:F2}, {arrMerge[2]:F2}, {arrMerge[3]:F2}, {arrMerge[4]:F2}");
    }
}