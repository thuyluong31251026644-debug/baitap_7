
internal class Phan_1cb
{
    static void Main(string[] args)
    {
        Bai1();
        Bai2();
        Bai3();
        Bai4();
        Bai5();
        Bai6();
        Bai7();
    }
    //Bài 1: Nhập và xuất mảng 1 chiều
    static void Bai1()
    {
        int n = int.Parse(Console.ReadLine());
        int[] a = new int[n];
        Console.Write("Nhap mang bai 1: ");
        string[] input = Console.ReadLine().Split(' ');
        for (int i = 0; i < n; i++)
        {
            a[i] = int.Parse(input[i]);
        }
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine(a[i] + " ");
        }
    }
    //Bài 2: Tính tổng và trung binh cộng của mảng 1 chiều
    static void Bai2()
    {
        int n = int.Parse(Console.ReadLine());

        double[] a = new double[n];
        Console.Write("Nhap mang bai 2: ");

        string[] input = Console.ReadLine().Split(' ');

        for (int i = 0; i < n; i++)
        {
            a[i] = double.Parse(input[i]);
        }

        double sum = 0;

        for (int i = 0; i < n; i++)
        {
            sum += a[i];
        }

        Console.WriteLine($"Tong: {sum:F2} Trung binh cong: {(sum / n):F2}");
    }
    //Bài 3: Tìm phần tử lớn nhất và nhỏ nhất trong mảng 1 chiều
    static void Bai3()
    {
        int n = int.Parse(Console.ReadLine());
        double[] a = new double[n];
        Console.Write("Nhap mang bai 3: ");
        string[] input = Console.ReadLine().Split(' ');
        for (int i = 0; i < n; i++)
        {
            a[i] = double.Parse(input[i]);
        }
        double max = a[0];
        double min = a[0];
        for (int i = 1; i < n; i++)
        {
            if (a[i] > max)
            {
                max = a[i];
            }
            if (a[i] < min)
            {
                min = a[i];
            }
        }
        Console.WriteLine($"Phan tu lon nhat: {max:F2} Phan tu nho nhat: {min:F2}");
    }
    //Bài 4: Đếm số chẵn và số lẻ trong mảng 1 chiều
    static void Bai4()
    {
        int n = int.Parse(Console.ReadLine());
        int[] a = new int[n];
        Console.Write("Nhap mang bai 4: ");
        string[] input = Console.ReadLine().Split(' ');
        for (int i = 0; i < n; i++)
        {
            a[i] = int.Parse(input[i]);
        }
        int evenCount = 0;
        int oddCount = 0;
        for (int i = 0; i < n; i++)
        {
            if (a[i] % 2 == 0)
            {
                evenCount++;
            }
            else
            {
                oddCount++;
            }
        }
        Console.WriteLine($"So chan: {evenCount} So le: {oddCount}");
    }
    //Bài 5: Tìm kiếm một số trong mảng 1 chiều
    static void Bai5()
    {
        int n = int.Parse(Console.ReadLine());
        int[] a = new int[n];
        Console.Write("Nhap mang bai 5: ");
        string[] input = Console.ReadLine().Split(' ');
        for (int i = 0; i < n; i++)
        {
            a[i] = int.Parse(input[i]);
        }
        int x = int.Parse(Console.ReadLine());
        bool found = false;
        for (int i = 0; i < n; i++)
        {
            if (a[i] == x)
            {
                found = true;
                break;
            }
        }
        if (found)
        {
            Console.WriteLine($"{x} co trong mang.");
        }
        else
        {
            Console.WriteLine($"{x} khong co trong mang.");
        }
    }
    //Bài 6: đảo ngược mảng 1 chiều
    static void Bai6()
    {
        int n = int.Parse(Console.ReadLine());
        int[] a = new int[n];
        Console.Write("Nhap mang bai 6: ");
        string[] input = Console.ReadLine().Split(' ');
        for (int i = 0; i < n; i++)
        {
            a[i] = int.Parse(input[i]);
        }
        for (int i = n - 1; i >= 0; i--)
        {
            Console.Write(a[i] + " ");
        }
    }
    //Bài 7: Kiểm tra mảng đối xứng
    static void Bai7()
    {
        int n = int.Parse(Console.ReadLine());
        int[] a = new int[n];
        Console.Write("Nhap mang bai 7: ");
        string[] input =Console.ReadLine().Split(" ");
        for (int i = 0;i<n; i++)
        {
            a[i]= int.Parse(input[i]);
        }
        bool check = true;
        for (int i = 0; i < n/ 2; i++) 
        { 
            if (a[i] != a[n-1-i])
            {
                check = false;
                break;

            }    
        } 
        if (check)
        {
            Console.WriteLine("YES");
        }
        else
        {
            Console.WriteLine("NO");
        }

    }
}