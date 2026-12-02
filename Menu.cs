using System;
using System.Collections.Generic;
using System.Text;

namespace lab_5
{
    /// <summary>
    /// класс образующий меню и собирающий все классы 
    /// </summary>
    public  class Menu 
    {
        /// <summary>
        /// метод для разбивания меню по функциям к доступу к которым нужно ввести число
        /// </summary>
        public  void MainMenu() 
        {
            Console.CursorVisible = false;
            bool working = true;

            while (working)
            {
                Console.Write("1) отгадай ответ\n2) Об авторе\n3) выход\n 4)сортировка массива\n 5) Тетрис\n ");
                int a = UserInput.ReadInt("введи число");

                switch (a)
                {
                    case 1:
                        GuessGame.Game();
                        break;
                    case 2:
                        About();
                        break;
                    case 3:
                        if (AskExit())
                        {
                            working = false;
                        }
                        break;
                    default:
                        Console.WriteLine(" работает только  1 2 3 4 5");
                        break;
                    case 4:
                    
                        Console.WriteLine("\n--- Демонстрация конструктора БЕЗ параметров (длина 10) ---");
                        Massive arr1 = new Massive(); // Вызов без параметров
                        arr1.SortArray();

                        Console.WriteLine("\n--- Демонстрация конструктора С параметрами ---");
                        int len = UserInput.ReadInt("Введи длину массива: ");
                        Massive arr2 = new Massive(len); // Вызов с параметром
                        arr2.SortArray();
                        Console.ReadKey();
                        break; 
                        
                    case 5:
                        Tetris tet = new Tetris();
                        tet.StartTetris();
                        break;
                }

            }
        }
        /// <summary>
        /// об авторе
        /// </summary>
         void About()
        {
            Console.WriteLine("Чекалин Арсений Олегович \n 6104-090301D");
        }
        /// <summary>
        /// запрашивает подтверждение выхода  из программы
        /// </summary>
        /// <returns>возвращает true если введена буква y (yes) 
        /// возвращает fallse если введена буква n (no)</returns>
         bool AskExit()
        {
            string answer = "";
            while (answer != "y" && answer != "n")
            {
                Console.WriteLine("выйти y/n");
                answer = Console.ReadLine();
                if (answer != "y" && answer != "n")
                {
                    Console.WriteLine("ошибка");
                }
            }
            if (answer == "y")
                return true;
            else
                return false;
        }
    }

}

