using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ДЗ_Сиспл_код
{
    internal class Program
    {
        /*static int[] Resize(int[] arr, int size)
        {
            int[] newArray = new int[size];

            int count = Math.Min(arr.Length, size);

            for (int i = 0; i < count; i++)
            {
                newArray[i] = arr[i];
            }
            return newArray;
        }
        static void Main(string[] args)
        {
            int[] myArray = { 1, 2, 3, 4, 5, 6, 7 };

            for (int i = 0; i < myArray.Length; i++)
            {
                Console.WriteLine(myArray[i]);
            }

            Console.WriteLine("Введите размер массива");

            int oldSize = myArray.Length;

            int newSize = Convert.ToInt32(Console.ReadLine());

            myArray = Resize(myArray, newSize);

            if (newSize > oldSize)
            {
                Console.WriteLine("Введите дополнительные эллементы в массив");
                for (int i = oldSize  ; i < newSize ; i++)
                {
                    Console.WriteLine($"Введите {i + 1} эллемент");
                    myArray[i] = Convert.ToInt32(Console.ReadLine());
                }
            }
            
            Console.WriteLine("Окончательный массив");

            for (int i = 0; i < myArray.Length; i++)
            {
                Console.WriteLine(myArray[i]);
            }
        }
        */
        static int[] Resize(int[] arr, int size)
        {
            int[] newarr = new int[size];

            int count;

            if (arr.Length < size)
            {
                count = arr.Length;
            }
            else
            {
                count = size;
            }

            for (int i = 0; i < count; i++)
            {
                newarr[i] = arr[i];
            }
            return newarr;
        }
        static void Main(string[] args)
        {
            int[] myArray = { 1, 2, 3, 4, 5 };

            myArray = Resize(myArray, 4);

            for (int i = 0; i < myArray.Length; i++)
            {
                Console.WriteLine(myArray[i]);
            }

        }
    }
}

