using System;

namespace WorldProject
{
    public class WorldSort
    {
        public static void BubbleSort(int[] items)
        {
            int n = items.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (items[j] > items[j + 1])
                    {
                        int temp = items[j];
                        items[j] = items[j + 1];
                        items[j + 1] = temp;
                    }
                }
            }
        }

        public static void SelectionSort(int[] items)
        {
            int n = items.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (items[j] < items[minIdx])
                    {
                        minIdx = j;
                    }
                }
                int temp = items[minIdx];
                items[minIdx] = items[i];
                items[i] = temp;
            }
        }

        public static void PrintArray(int[] arr)
        {
            foreach (int item in arr)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }

        public static void Main(string[] args)
        {
            int[] data = { 5, 2, 8, 1, 9 };
            
            Console.WriteLine("Original data:");
            PrintArray(data);

            int[] bubbleData = (int[])data.Clone();
            BubbleSort(bubbleData);
            Console.WriteLine("Bubble sort result:");
            PrintArray(bubbleData);

            int[] selectionData = (int[])data.Clone();
            SelectionSort(selectionData);
            Console.WriteLine("Selection sort result:");
            PrintArray(selectionData);
        }
    }
}
