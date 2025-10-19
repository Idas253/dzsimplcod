using System; 
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ДЗ_3
{
    internal class Program
    {
        static int[] DeletFirstElement(int[] arr)
        {
            int[] newarr = new int[arr.Length - 1];

            for (int i = 0; i < newarr.Length; i++)
            {
                newarr[i] = arr[i + 1];
            }
            return newarr;
        }
        static int[] DeletLastElement(int[] arr)
        {
            int[] newarr = new int[arr.Length - 1];

            for (int i = 0; i < newarr.Length; i++)
            {
                newarr[i] = arr[i];
            }
            return newarr;
        }
        static int[] DeletElementTheIndex(int[] arr, int index)
        {
            int[] newarr = new int[arr.Length - 1];

            for (int i = 0; i < newarr.Length; i++)
            {
                if (i < index)
                {
                    newarr[i] = arr[i];
                }
                else
                {
                    newarr[i]=arr[i+1];
                }
            }
            return newarr;
        }
        static void Main(string[] args)
        {
            Random random = new Random();

            Console.WriteLine("Написать методы для удаления первого элемента массива, последнего элемента массива и элемента по указанному индексу");

            Console.WriteLine("Введите колличество эллементов в массиве");

            int n = Convert.ToInt32(Console.ReadLine());

            int[] myArray = new int[n];

            Console.WriteLine("Изначальный массив");

            for (int i = 0; i < myArray.Length; i++)
            {
                myArray[i] = random.Next(1, 100);

                Console.Write($"{myArray[i]}\t");
            }

            myArray = DeletFirstElement(myArray);

            Console.WriteLine();

            Console.WriteLine("Массив без первого элемента");

            for (int i = 0; i < myArray.Length; i++)
            {
                Console.Write($"{myArray[i]}\t");
            }

            myArray = DeletLastElement(myArray);

            Console.WriteLine();

            Console.WriteLine("Массив без последнего элемента");

            for (int i = 0; i < myArray.Length; i++)
            {
                Console.Write($"{myArray[i]}\t");
            }

            Console.WriteLine();

            Console.WriteLine("Какой эллемент массива хотите удалить?");

            int index = Convert.ToInt32(Console.ReadLine());

            myArray = DeletElementTheIndex(myArray, index);


            Console.WriteLine("Массив без элемента по указаному индексу");

            for (int i = 0; i < myArray.Length; i++)
            {
                Console.Write($"{myArray[i]}\t");
            }





        }
    }
}
