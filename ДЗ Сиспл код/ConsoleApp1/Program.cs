using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        /* static int[] OneSize(int[] arr, int newElement)
         {
            int[] newArr = new int[arr.Length + 1];

             newArr[0] = newElement; // в дальнейшем коде организуется ввод с калавиатуры

             for (int i = 0; i < arr.Length; i++) //arr.Length потомучто мне нужно n этераций, а не n + 1 потому что начинаю не с 0 а с 1 индекса
             {
                 newArr[i + 1] = arr[i]; // переносим эллементы массива на 1 индекс в перед i+1 = arr[i], тоесть начинаем не с 0 индекса а с первого, чтобы 0 был пустой
             }
             return newArr;// это как result, в скобки при создания метода, мы вносим параметры, а итоговый ответ все равно мы записываем в newArr и возвращаем ответом в метод
         }
         static int[] LastSize(int[] arr,int newElement) // добавление элемента в конец массива
         {
             int[] newArr = new int[arr.Length + 1];

             for (int i = 0; i < arr.Length; i++)
             {
                 newArr[i] = arr[i];
             }
             newArr[newArr.Length - 1] = newElement;// -1 потому что массив начинается с 0 а поле length с 1 

             return newArr;
         }
         static int[] ChangeElemntIndex(int[] arr,int index, int element)
         {
             int[] newArr = new int[arr.Length + 1];

             for (int i = 0; i < newArr.Length; i++)
             {
                 if (i < index)// если i меньше index который хочет поменять пользователь, то мы просто копируем 
                 {
                     newArr[i] = arr[i];
                 }
                 else if (i == index)
                 {
                     newArr[i] = element;
                 }
                 else
                 {
                     newArr[i] = arr[i - 1];
                 }
             }
             return newArr;
         }
         static void Main(string[] args)
         {
             Console.WriteLine("Написать методы для добавления элемента в начало массива, в конец массива и по указанному индексу");

             int[] myArray = { 1, 2, 3, 4, 5, 6 };

             Console.WriteLine("Здесь добавится новый элемент в массив");

             Console.WriteLine("Введите новый элемент");

             int a = Convert.ToInt32(Console.ReadLine());

             myArray = OneSize(myArray, a);

             for (int i = 0; i < myArray.Length; i++)
             {
                 Console.Write($"{myArray[i]} \t");
             }
             Console.WriteLine();

             Console.WriteLine("Здесь добавится новый элемент в конец массива");

             Console.WriteLine("Введите новый элемент");

             int lastElement = Convert.ToInt32(Console.ReadLine());

             myArray = LastSize(myArray, lastElement);

             for (int i = 0; i < myArray.Length; i++)
             {
                 Console.Write($"{myArray[i]} \t");
             }
             Console.WriteLine();

             Console.WriteLine("Здесь добавится новый элемент по указанному индексу");

             Console.WriteLine();

             for (int i = 0; i < myArray.Length; i++)
             {
                 Console.Write($"Индексы массива{i}-Эллмент под этим индексом{myArray[i]}\t");
                 Console.WriteLine();
             }
             Console.WriteLine();

             Console.WriteLine("Введите индекс который хотите изменить");

             Console.WriteLine();

             int index = Convert.ToInt32(Console.ReadLine());

             Console.WriteLine("Введите новый элемент для нового индекс");

             Console.WriteLine();

             int newelement = Convert.ToInt32(Console.ReadLine());

             myArray = ChangeElemntIndex(myArray, index, newelement);

             Console.WriteLine("Окончательный массив со всеми изменениями");

             Console.WriteLine();

             for (int i = 0; i < myArray.Length; i++)
             {
                 Console.Write($"{myArray[i]} \t");
             }
             Console.WriteLine("ВСЕ");
          }*/

         static int[] CreateNewFirstElement(int[] arr)
         {
            int[]newarr = new int[arr.Length + 1];

            newarr[0] = 1;

            for (int i = 0; i < arr.Length; i++)
            {
                newarr[i + 1] = arr[i];
            }
            return newarr;
         }
        static int[] CreateNewLastElement(int[] arr)
        {
            int[] newarr = new int[arr.Length + 1];

            for (int i = 0; i < arr.Length; i++)
            {
                newarr[i] = arr[i];
            }
            newarr[arr.Length] = 10;
            return newarr;
        }
        static int[] CreateNewElementInIndex(int[] arr,int index)
        {
            int[]newarr = new int[arr.Length + 1];

            for (int i = 0; i < newarr.Length; i++)
            {
                if (i < index)
                {
                    newarr[i] = arr[i];
                }
                else if (index == i)
                {
                    newarr[i] = 0;
                }
                else
                {
                    newarr[i] = arr[i - 1];
                }
            }
            return newarr;

        }

        static void Main(string[] args)
        {
            Console.WriteLine("Написать методы для добавления элемента в начало массива, в конец массива и по указанному индексу");

            int[] myArray = { 1, 2, 3, 4, 5 };

            myArray = CreateNewFirstElement(myArray);

            for (int i = 0; i < myArray.Length; i++)
            {
                Console.Write($"{myArray[i]}\t");
            }

            Console.WriteLine();

            myArray = CreateNewLastElement(myArray);

            for (int i = 0; i < myArray.Length; i++)
            {
                Console.Write($"{myArray[i]}\t");
            }

            Console.WriteLine();

            myArray = CreateNewElementInIndex(myArray, 3);

            for (int i = 0; i < myArray.Length; i++)
            {
                Console.Write($"{myArray[i]}\t");
            }
        }
    }
}
