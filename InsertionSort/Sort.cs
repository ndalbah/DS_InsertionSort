using System;
namespace InsertionSort
{
	public class Sort
	{
        public static void Insertion_Sort_Ascending(int[] array)
        {
            for(int i = 1; i < array.Length; i++)
            {
                int temp = array[i];
                int j = i - 1;

                while (j >= 0 && array[j] > temp)
                {
                    array[j + 1] = array[j];
                    j--;
                }
                array[j + 1] = temp;
            }
        }

        public static void Insertion_Sort_Descending(int[] array)
        {
            for(int i = (array.Length-2); i >= 0; i--)
            {
                int temp = array[i];
                int j = i + 1;

                while (j <= (array.Length-1) && array[j] > temp) 
                {
                    array[j - 1] = array[j];
                    j++;
                }
                array[j - 1] = temp;
            }
        }

        public static void Display(int[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i]);
                if (i != array.Length - 1)
                {
                    Console.Write(" , ");
                }
            }
        }
    }
}

