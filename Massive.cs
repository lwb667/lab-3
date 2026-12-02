using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace lab_5
{
    /// <summary>
    /// работа с массивом целочисленных чисел 
    /// </summary>
    public class Massive
    {
        /// <summary>
        /// внутренний массив целых чисел
        /// </summary>
        private int[] _array;
        /// <summary>
        /// длина массива
        /// </summary>
        private int _length;
        /// <summary>
        /// конструктор без параметров
        /// создает маасив длинной 10 заполеннный числами от 1 до 100
        /// </summary>
        public Massive()
        {
            _length = 10;
            _array = CreateArray(_length);
        }
        /// <summary>
        ///     конструктор с параметрами
        ///     создает маасив длинной 10 заполеннный числами от 1 до 100
        /// </summary>
        /// <param name="length">длина массива</param>
        public Massive(int length)
        {
            _length = length;
            _array = CreateArray(_length);
        }
        /// <summary>
        /// сортирует массив 2 способами (пузырьком и вставками) 
        /// считает время сортировки  и выводит его 
        /// </summary>
        public void SortArray()
        {
            /*int length = ReadLength(); 
            int[] array1 = CreateArray(length);*/

            int[] array2 = CopyArray(_array);

            Console.WriteLine("массив до сортировки");
            PrintArray(_array);

            Stopwatch sw = new Stopwatch();


            sw.Start();
            InsertionSort(_array);
            sw.Stop();
            double time1 = sw.Elapsed.TotalSeconds;


            sw.Restart();
            BubbleSort(array2);
            sw.Stop();
            double time2 = sw.Elapsed.TotalSeconds;

            Console.WriteLine("после сортировки вставками:");
            PrintArray(_array);
            Console.WriteLine("после сортировки пузырем:");
            PrintArray(array2);
            Console.WriteLine($"время вставки {time1}");
            Console.WriteLine($"время пузырьком {time2}");
        }


        /*  int ReadLength()
         {
             int length = UserInput.ReadInt("введи длину массива"); 
             while (length <= 0)
             {
                 Console.WriteLine("длина должна быть больше 0!");
                 length = UserInput.ReadInt("введи длину массива");
             }
             return length;
         }*/
        /// <summary>
        /// создает новый масссив от 1 до 100
        /// </summary>
        /// <param name="_length"> длина массива </param>
        /// <returns>возвращает заполненный массив от 1 до 1000</returns>

        private int[] CreateArray(int _length)
        {
            int[] arr = new int[_length];
            Random rnd = new Random();
            for (int i = 0; i < _length; i++)
            {
                arr[i] = rnd.Next(1, 100);
            }
            return arr;
        }

        /// <summary>
        /// создает клон созданного массива
        /// </summary>
        /// <param name="list">новый массив копия созданного</param>
        /// <returns>идентичный новый массив такой же как созданный изначально</returns>
        private int[] CopyArray(int[] list)
        {
            return (int[])list.Clone();
        }
        /// <summary>
        /// выводит массив на экран если массив до 10 элементов
        /// если массив больше 10 элементов то выдает ошибку
        /// </summary>
        /// <param name="arr">массив целых чисел</param>

        private void PrintArray(int[] arr)
        {
            if (arr.Length > 10)
            {
                Console.WriteLine("массивы не выведены тк длина больше 10");
                return;
            }
            foreach (int i in arr)
            {
                Console.WriteLine($"{i}");
            }
        }

        /// <summary>
        /// сортирует масссив вставкой 
        /// </summary>
        /// <param name="array">массив для сортировки (изменяется в процессе)</param>
        private void InsertionSort(int[] array)
        {
            for (int i = 1; i < array.Length; i++)
            {
                int key = array[i];
                int index = i - 1;
                while (index >= 0 && array[index] > key)
                {
                    array[index + 1] = array[index];
                    index--;
                }
                array[index + 1] = key;
            }
        }

        /// <summary>
        /// сортирует массив  пузырьком
        /// </summary>
        /// <param name="array">    массив для сортировки(изменяется в процессе)</param>
        /// <returns>возвращает отсортировавнный массив по возрастанию</returns>
        private int[] BubbleSort(int[] array)
        {
            int length = array.Length;
            while (length != 0)
            {
                int maxIndex = 0;
                for (int i = 1; i < length; i++)
                {
                    if (array[i] < array[i - 1])
                    {
                        int temp = array[i - 1];
                        array[i - 1] = array[i];
                        array[i] = temp;
                        maxIndex = i;
                    }
                }
                length = maxIndex;
            }
            return array;
        }
    }
}
