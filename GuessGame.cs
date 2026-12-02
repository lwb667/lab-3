using System;
using System.Collections.Generic;
using System.Text;

namespace lab_5
{
    /// <summary>
    /// игра в статичном классе "угадай правильный ответ"
    /// считает количество попыток и после определенного кол-ва выдает правильный ответ
    /// </summary>
    public static class GuessGame 
    {
        /// <summary>
        /// начало игры. выводится пример, спрашиваются данные, запускает процесс угадывания
        /// </summary>
        public static void Game()
        {
            
            Console.WriteLine("отгадай ответ");
            Console.WriteLine("ln^2b");
            Console.WriteLine("------");
            Console.WriteLine("cos(a)-1");
            double alpha = UserInput.ReadDouble("введи alpha");
            double znamenatel = (Math.Cos(alpha) - 1);
            while (Math.Abs(znamenatel) < 0.01)
            {
                Console.WriteLine("знаменатель равен нулю");
                alpha = UserInput.ReadDouble("введи alpha");
                znamenatel = (Math.Cos(alpha) - 1);
            }

            double b = UserInput.ReadDouble("введи b:");
            while (b <= 0)
            {
                Console.WriteLine("b=0");
                b = UserInput.ReadDouble("введи b");
            }

            double res = Calculate(alpha, b);
            res = Math.Round(res, 2);
            GuessGameTries(res);
        }
       /// <summary>
       ///  статичный метод, для вычисления правильного ответа(который нужно угадать)
       /// </summary>
       /// <param name="a">угол косинуса в радианах </param>
       /// <param name="b">логарифмируемое в натуральном логарифме</param>
       /// <returns>возвращает результат типа double</returns>
        static double Calculate(double a, double b)
        {
            return Math.Pow(Math.Log(b), 2) / (Math.Cos(a) - 1);
        }
        /// <summary>
        /// метод, счетчик попыток
        /// </summary>
        /// <param name="res">результат правильный</param>
        static void GuessGameTries(double res)
        {
            int tries = 3;
            bool guess = false;
            while (tries > 0 && !guess)
            {
                Console.WriteLine("каков результат вычисления?");
                double ans = UserInput.ReadDouble("какой результат?");
                ans = Math.Round(ans, 2);
                if (res == ans)
                    guess = true;
                else
                    tries--;
                Console.WriteLine($"попыток осталось {tries}");
            }
            if (guess)
                Console.WriteLine("правильно");

            else
            {
                Console.WriteLine($"правильный ответ {res}");
            }
        }
    }
}


