using System;
using System.Collections.Generic;
using System.Linq;

namespace BaitapBuoi8
{
    class Program
    {
        static void Main(string[] args)
        {
            // Thiết lập để hiển thị tiếng Việt trong Console
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== BÀI TẬP BUỔI 8: QUẢN LÝ MẢNG SỐ NGUYÊN ===");

            // --- PHẦN 1: THAO TÁC CƠ BẢN ---
            Console.WriteLine("\n--- PHẦN 1: THAO TÁC CƠ BẢN ---");
            Console.Write("Nhập số lượng phần tử n: ");
            int n = int.Parse(Console.ReadLine() ?? "0");
            int[] arr = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nhập phần tử thứ {i}: ");
                arr[i] = int.Parse(Console.ReadLine() ?? "0");
            }

            // In mảng xuôi và ngược
            Console.Write("Mảng theo chiều xuôi: ");
            for (int i = 0; i < n; i++) Console.Write(arr[i] + " ");
            Console.WriteLine();

            Console.Write("Mảng theo chiều ngược: ");
            for (int i = n - 1; i >= 0; i--) Console.Write(arr[i] + " ");
            Console.WriteLine();

            // Tính tổng và trung bình cộng
            long sum = 0;
            foreach (int x in arr) sum += x;
            double average = (double)sum / n;
            Console.WriteLine($"Tổng các phần tử: {sum}");
            Console.WriteLine($"Trung bình cộng: {average:F2}");

            // Tìm Max và Min
            int max = arr[0], min = arr[0];
            foreach (int x in arr)
            {
                if (x > max) max = x;
                if (x < min) min = x;
            }
            Console.WriteLine($"Giá trị lớn nhất (Max): {max}");
            Console.WriteLine($"Giá trị nhỏ nhất (Min): {min}");


            // --- PHẦN 2: XỬ LÝ LOGIC ---
            Console.WriteLine("\n--- PHẦN 2: XỬ LÝ LOGIC ---");
            
            // Đếm chẵn, lẻ, số nguyên tố
            int countsChan = 0, countsLe = 0, countsNT = 0;
            foreach (int x in arr)
            {
                if (x % 2 == 0) countsChan++;
                else countsLe++;

                if (IsPrime(x)) countsNT++;
            }
            Console.WriteLine($"Số chẵn: {countsChan}, Số lẻ: {countsLe}, Số nguyên tố: {countsNT}");

            // Sắp xếp mảng (Sử dụng Bubble Sort)
            int[] sortedArr = (int[])arr.Clone(); // Sao chép để không làm mất mảng gốc
            for (int i = 0; i < sortedArr.Length - 1; i++)
            {
                for (int j = 0; j < sortedArr.Length - i - 1; j++)
                {
                    if (sortedArr[j] > sortedArr[j + 1])
                    {
                        int temp = sortedArr[j];
                        sortedArr[j] = sortedArr[j + 1];
                        sortedArr[j + 1] = temp;
                    }
                }
            }
            Console.Write("Mảng sau khi sắp xếp tăng dần: ");
            foreach (int x in sortedArr) Console.Write(x + " ");
            Console.WriteLine();

            // Tìm kiếm vị trí x
            Console.Write("Nhập giá trị x cần tìm: ");
            int searchX = int.Parse(Console.ReadLine() ?? "0");
            List<int> positions = new List<int>();
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == searchX) positions.Add(i);
            }
            if (positions.Count > 0)
                Console.WriteLine($"Giá trị {searchX} xuất hiện tại các vị trí: " + string.Join(", ", positions));
            else
                Console.WriteLine($"Giá trị {searchX} không tồn tại trong mảng.");


            // --- PHẦN 3: BIẾN ĐỔI MẢNG ---
            Console.WriteLine("\n--- PHẦN 3: BIẾN ĐỔI MẢNG ---");

            // Xóa phần tử tại vị trí k
            Console.Write("Nhập vị trí k cần xóa (0 đến n-1): ");
            int kXoa = int.Parse(Console.ReadLine() ?? "-1");
            if (kXoa >= 0 && kXoa < arr.Length)
            {
                int[] arrAfterDelete = new int[arr.Length - 1];
                for (int i = 0, j = 0; i < arr.Length; i++)
                {
                    if (i == kXoa) continue;
                    arrAfterDelete[j++] = arr[i];
                }
                Console.Write("Mảng sau khi xóa: ");
                foreach (int x in arrAfterDelete) Console.Write(x + " ");
                Console.WriteLine();
                // (Lưu ý: Để đơn giản các bước sau, ta vẫn dùng mảng arr gốc hoặc cập nhật lại arr = arrAfterDelete tùy nhu cầu)
            }
            else Console.WriteLine("Vị trí xóa không hợp lệ.");

            // Chèn phần tử v vào vị trí k
            Console.Write("Nhập giá trị v muốn chèn: ");
            int vChen = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Nhập vị trí k muốn chèn: ");
            int kChen = int.Parse(Console.ReadLine() ?? "-1");
            if (kChen >= 0 && kChen <= arr.Length)
            {
                int[] arrAfterInsert = new int[arr.Length + 1];
                for (int i = 0, j = 0; i < arrAfterInsert.Length; i++)
                {
                    if (i == kChen) arrAfterInsert[i] = vChen;
                    else arrAfterInsert[i] = arr[j++];
                }
                Console.Write("Mảng sau khi chèn: ");
                foreach (int x in arrAfterInsert) Console.Write(x + " ");
                Console.WriteLine();
            }
            else Console.WriteLine("Vị trí chèn không hợp lệ.");

            // Tần suất xuất hiện
            Console.WriteLine("Tần suất xuất hiện của các phần tử:");
            Dictionary<int, int> tanSuat = new Dictionary<int, int>();
            foreach (int x in arr)
            {
                if (tanSuat.ContainsKey(x)) tanSuat[x]++;
                else tanSuat[x] = 1;
            }
            foreach (var item in tanSuat)
            {
                Console.WriteLine($"Phần tử {item.Key}: xuất hiện {item.Value} lần");
            }

            Console.WriteLine("\nBấm phím bất kỳ để kết thúc...");
            Console.ReadKey();
        }

        // Hàm kiểm tra số nguyên tố
        static bool IsPrime(int number)
        {
            if (number < 2) return false;
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }
    }
}
