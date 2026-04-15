using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace daumilo
{
    internal class Program
    {
            static void Main(string[] args)
        {
            int[] arr = NhapMang();

            Console.WriteLine("Mang vua nhap:");
            InMang(arr);

            Console.WriteLine("Phan tu lon nhat: " + Max(arr));

            Console.WriteLine("Mang da sap xep tang dan chua? " + KiemTraTangDan(arr));

            SapXepTangDan(arr);
            Console.WriteLine("Mang sau khi sap xep tang dan:");
            InMang(arr);

            TachChanLe(arr);
        }
            static int[] NhapMang()
            {
                Console.Write("Nhap so phan tu n = ");
                int n = int.Parse(Console.ReadLine());

                int[] a = new int[n];

                for (int i = 0; i < n; i++)
                {
                    Console.Write("a[" + i + "] = ");
                    a[i] = int.Parse(Console.ReadLine());
                }

                return a;
            }
            static void InMang(int[] a)
            {
                foreach (int x in a)
                {
                    Console.Write(x + " ");
                }
                Console.WriteLine();
            }
            static int Max(int[] a)
            {
                int max = a[0];
                foreach (int x in a)
                {
                    if (x > max)
                        max = x;
                }
                return max;
            }
            static bool KiemTraTangDan(int[] a)
            {
                for (int i = 0; i < a.Length - 1; i++)
                {
                    if (a[i] > a[i + 1])
                        return false;
                }
                return true;
            }
            static void SapXepTangDan(int[] a)
            {
                for (int i = 0; i < a.Length - 1; i++)
                {
                    for (int j = i + 1; j < a.Length; j++)
                    {
                        if (a[i] > a[j])
                        {
                            int temp = a[i];
                            a[i] = a[j];
                            a[j] = temp;
                        }
                    }
                }
            }

            static void TachChanLe(int[] a)
            {
                Console.Write("Mang chan: ");
                foreach (int x in a)
                {
                    if (x % 2 == 0)
                        Console.Write(x + " ");
                }

                Console.Write("\nMang le: ");
                foreach (int x in a)
                {
                    if (x % 2 != 0)
                        Console.Write(x + " ");
                }
                Console.WriteLine();
            }
        }
    }
   
