using System;
using System.Collections.Generic;
using System.Text;

namespace lab_5
{
    /// <summary>
    /// статический класс для безопасного ввода данных с консоли
    /// включает методы чтения чисел с проверкой 
    /// </summary>
    public static class UserInput
    {
        /// <summary>
        /// запрашивает число   пока не будет введено корректное значение
        /// </summary>
        /// <param name="prompt">текст призыва ввода целого числа</param>
        /// <returns></returns>

        public static int ReadInt(string prompt)
        {
            int number = 0;
            bool ok = false;
            while (!ok)
            {
                Console.WriteLine(prompt);
                if (int.TryParse(Console.ReadLine(), out number))
                    ok = true;
                else
                    Console.WriteLine("Ошибка!");
            }
            return number;
        }
        /// <summary>
        /// запрашивает число   пока не введено корректное значение 
        /// </summary>
        /// <param name="prompt">число типа doubele  с плавающей запятой</param>
        /// <returns></returns>
         public static double ReadDouble(string prompt)
        {
            double result = 0;
            bool ok = false;
            while (!ok)
            {
                Console.WriteLine(prompt);
                if (double.TryParse(Console.ReadLine(), out result))
                    ok = true;
                else
                    Console.WriteLine("Ошибка! Введи число.");
            }
            return result;
        }
    }
}
