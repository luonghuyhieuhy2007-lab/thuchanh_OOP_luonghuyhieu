using System;

namespace Bài_2
{
    public abstract class DaySo
    {
        protected int[] arr;

        public int[] Arr
        {
            get { return arr; }
            set { arr = value; }
        }

        public DaySo()
        {
            arr = new int[0];
        }

        public DaySo(int[] inputArr)
        {
            if (inputArr != null)
            {
                arr = new int[inputArr.Length];
                Array.Copy(inputArr, arr, inputArr.Length);
            }
            else
            {
                arr = new int[0];
            }
        }

        public virtual void Nhap()
        {
            int n;
            do
            {
                Console.Write("Nhap so luong phan tu: ");
            } while (!int.TryParse(Console.ReadLine(), out n) || n < 0);

            arr = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"a[{i}] = ");
                while (!int.TryParse(Console.ReadLine(), out arr[i]))
                {
                    Console.Write($"Gia tri khong hop le, nhap lai a[{i}] = ");
                }
            }
        }

        public virtual void Hien()
        {
            if (arr == null || arr.Length == 0)
            {
                Console.WriteLine("Day rong.");
                return;
            }

            Console.WriteLine(string.Join(" ", arr));
        }

        public abstract void Sort();
    }

    public class QuickSort : DaySo
    {
        public QuickSort() : base() { }

        public QuickSort(int[] inputArr) : base(inputArr) { }

        public override void Sort()
        {
            if (arr == null || arr.Length <= 1) return;
            QuickSortRecursive(0, arr.Length - 1);
        }

        private void QuickSortRecursive(int left, int right)
        {
            if (left >= right) return;

            int pivotIndex = Partition(left, right);
            QuickSortRecursive(left, pivotIndex - 1);
            QuickSortRecursive(pivotIndex + 1, right);
        }

        private int Partition(int left, int right)
        {
            int pivot = arr[right];
            int i = left - 1;

            for (int j = left; j < right; j++)
            {
                if (arr[j] <= pivot)
                {
                    i++;
                    int temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                }
            }

            int swapTemp = arr[i + 1];
            arr[i + 1] = arr[right];
            arr[right] = swapTemp;

            return i + 1;
        }
    }

    public class BubbleSort : DaySo
    {
        public BubbleSort() : base() { }

        public BubbleSort(int[] inputArr) : base(inputArr) { }

        public override void Sort()
        {
            if (arr == null || arr.Length <= 1) return;

            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                bool swapped = false;
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                        swapped = true;
                    }
                }
                if (!swapped) break;
            }
        }
    }

    public class SelectionSort : DaySo
    {
        public SelectionSort() : base() { }

        public SelectionSort(int[] inputArr) : base(inputArr) { }

        public override void Sort()
        {
            if (arr == null || arr.Length <= 1) return;

            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (arr[j] < arr[minIndex])
                    {
                        minIndex = j;
                    }
                }

                if (minIndex != i)
                {
                    int temp = arr[i];
                    arr[i] = arr[minIndex];
                    arr[minIndex] = temp;
                }
            }
        }
    }

    public class InsertionSort : DaySo
    {
        public InsertionSort() : base() { }

        public InsertionSort(int[] inputArr) : base(inputArr) { }

        public override void Sort()
        {
            if (arr == null || arr.Length <= 1) return;

            int n = arr.Length;
            for (int i = 1; i < n; i++)
            {
                int key = arr[i];
                int j = i - 1;

                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            int[] sample = { 34, 7, 23, 32, 5, 62, 19 };

            DaySo[] algorithms =
            {
                new QuickSort(sample),
                new BubbleSort(sample),
                new SelectionSort(sample),
                new InsertionSort(sample)
            };

            foreach (DaySo algo in algorithms)
            {
                Console.WriteLine($"=== {algo.GetType().Name} ===");
                Console.Write("Truoc khi sap xep: ");
                algo.Hien();

                algo.Sort();

                Console.Write("Sau khi sap xep:   ");
                algo.Hien();
                Console.WriteLine();
            }

            Console.WriteLine("--- Thu nhap day moi voi QuickSort ---");
            DaySo customSort = new QuickSort();
            customSort.Nhap();
            Console.Write("Day vua nhap: ");
            customSort.Hien();
            customSort.Sort();
            Console.Write("Sau khi sap xep: ");
            customSort.Hien();

            Console.ReadKey();
        }
    }
}