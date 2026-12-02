using System;
using System.Collections.Generic;
using System.Text;

namespace lab_5
{
    /// <summary>
    /// создает класс реализующий игру в тетрис
    /// </summary>
    public class Tetris
    {
        /// <summary>
        ///константа размера поля (10x10)
        /// </summary>
        private const int FieldSize = 10;
        /// <summary>
        /// константа для движущегося блока 
        /// </summary>
        private const int MovingBl = 1;
        /// <summary>
        /// константа для остановившегося блока
        /// </summary>
        private const int StoppedBl = 2;
    /// <summary>
    /// сторона оборота изначально 0 (0+1=0+90гр)
    /// </summary>

        private int turn = 0;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="field">двумерный массив здающий поле</param>
        /// <param name="x">координата по горизонталиparam>
        /// <param name="y">координата по вертикали</param>

        private void SpawnZ(int[,] field, int x, int y)
        {
            field[y, x] = 1; field[y, x + 1] = MovingBl;
            field[y + 1, x + 1] = MovingBl;
            field[y + 2, x + 1] = MovingBl;
            field[y + 2, x + 2] = MovingBl;
        }
        /// <summary>
        /// создает случайно число 
        /// </summary>
        /// <param name="rnd"> перемення для создания случайного числа</param>
        /// <returns>случайное число в диапазоне 1-4</returns>


        private int Random(Random rnd)
        {
            int rr = rnd.Next(1, 5);
            return rr;
        }
        /// <summary>
        /// повзоляет управлять фигурой стрелочками на клавиатуре
        /// </summary>
        /// <param name="field">двумерный массив игрвого поля</param>
        /// <param name="x">кордината по горизонтали</param>
        /// <param name="y">координата по вертикали</param>
        /// <param name="figure"> номер фигуры</param>
        /// <param name="score">счет</param>

        private void HandleInput(int[,] field, ref int x, ref int y, int figure, int score)
        {
            DateTime start = DateTime.Now;
            while ((DateTime.Now - start).TotalMilliseconds < 400)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKey key = Console.ReadKey(true).Key;
                    switch (key)
                    {
                        case ConsoleKey.LeftArrow:
                            if (MoveLeft(field, x, y, figure))
                            {
                                EraseField(field);
                                x--;
                                SpawnRandom(field, x, y, figure);
                                Console.SetCursorPosition(0, 0); Console.Clear();
                                Printfield(field, score);
                            }
                            break;

                        case ConsoleKey.RightArrow:
                            if (MoveRight(field, x, y, figure))
                            {
                                EraseField(field);
                                x++;
                                SpawnRandom(field, x, y, figure);
                                Console.SetCursorPosition(0, 0); Console.Clear();
                                Printfield(field, score);
                            }
                            break;

                        case ConsoleKey.UpArrow:
                            if (Rotate(field, ref x, ref y, figure, true))
                            {
                                Console.SetCursorPosition(0, 0); Console.Clear();
                                Printfield(field, score);
                            }
                            break;

                        case ConsoleKey.DownArrow:
                            if (Rotate(field, ref x, ref y, figure, false))
                            {
                                Console.SetCursorPosition(0, 0); Console.Clear();
                                Printfield(field, score);
                            }
                            break;
                    }
                }
            }
        }
        /// <summary>
        /// проверка на возможность сдвига фигуры влево
        /// </summary>
        /// <param name="field"></param>
        /// <param name="x">координата по горизонтали</param>
        /// <param name="y">координата по вертикали</param>
        /// <param name="figure">номер фигуры</param>
        /// <returns>возвращает true  если можно сдвинуть влево 
        ///возвращает false  если нельзя сдвинуть фигуру влево </returns>
        private bool MoveLeft(int[,] field, int x, int y, int figure)
        {
            if (turn != 0) return CanPlace(field, x - 1, y, figure, turn);

            if (x == 0) return false;

            if (figure == 1)
            {
                if (field[y, x - 1] == StoppedBl || field[y + 1, x - 1] == StoppedBl) return false;
            }
            else if (figure == StoppedBl || figure == 3 || figure == 4)
            {
                if (field[y, x - 1] == StoppedBl) return false;
            }
            return true;
        }
        /// <summary>
        /// проверка на возможность сдвига фигуры вправо
        /// </summary>
        /// <param name="field"></param>
        /// <param name="x">координата по горизонтали</param>
        /// <param name="y">координата по вертикали</param>
        /// <param name="figure">номер фигуры</param>
        /// <returns>возвращает true  если можно сдвинуть вправо 
        ///возвращает false  если нельзя сдвинуть фигуру вправо </returns>
        private bool MoveRight(int[,] field, int x, int y, int figure)
        {
            if (turn != 0) return CanPlace(field, x + 1, y, figure, turn);

            if (figure == 1)
            {
                if (x + 2 == FieldSize) return false;
            }
            else
            {
                if (x + 3 == FieldSize) return false;
            }

            if (figure == 1)
            {
                if (field[y, x + 2] == StoppedBl || field[y + 1, x + 2] == StoppedBl) return false;
            }
            else if (figure == 2)
            {
                if (field[y, x + 3] == StoppedBl) return false;
            }
            else if (figure == 3)
            {
                if (field[y, x + 3] == 2 || field[y + 1, x + 3] == StoppedBl) return false;
            }
            else if (figure == 4)
            {
                if (field[y, x + 3] == StoppedBl) return false;
            }
            return true;
        }
        /// <summary>
        /// вывод сообщения об окончании игры и набранных за нее очков
        /// </summary>
        /// <param name="score">счет</param>
        /// <returns>false если игра закончена
        /// true если не закончена</returns>

        private bool GameOver(int score)
        {

            Console.SetCursorPosition(0, 0); Console.Clear();
            Console.WriteLine("GAME OVER!");
            //score = Counterscore * 200;
            Console.WriteLine($"финальный счет: {score}");
            return false;
        }
        /// <summary>
        /// создает случайную фигуру и заполняет ее единицами
        /// </summary>
        /// <param name="field">массив игрового поля</param>
        /// <param name="x">координата по горизонтали</param>
        /// <param name="y">координата по вретикали</param>
        /// <param name="figure">номер фигуры</param>

        private void SpawnRandom(int[,] field, int x, int y, int figure)
        {
            if (turn != 0)
            {
                DrawCurrent(field, x, y, figure);
                return;
            }

            if (figure == 1) SpawnSquare(field, x, y);
            else if (figure == 2) SpawnPalka(field, x, y);
            else if (figure == 3) SpawnL(field, x, y);
            else if (figure == 4) SpawnZ(field, x, y);
        }

        /// <summary>
        /// останавливает фигуру когда она становится на другую или когда падает на дно
        /// </summary>
        /// <param name="field">массив игрового поля</param>
        /// <param name="x">координата по горизонтали</param>
        /// <param name="y">координата по вретикали</param>
        /// <param name="figure">номер фигуры</param>
        private void StopFigures(int[,] field, int x, int y, int figure)
        {
            if (turn != 0)
            {
                StopCurrent(field, x, y, figure);
                turn = 0;
                return;
            }

            if (figure == 1)
            {
                field[y, x] = 2; field[y, x + 1] = StoppedBl;
                field[y + 1, x] = 2; field[y + 1, x + 1] = StoppedBl;
            }
            if (figure == 2)
            {
                field[y, x] = StoppedBl; field[y, x + 1] = StoppedBl; field[y, x + 2] = StoppedBl;
            }
            if (figure == 3)
            {
                field[y, x] = StoppedBl; field[y, x + 1] = StoppedBl; field[y, x + 2] = StoppedBl;
                field[y + 1, x + 2] = StoppedBl;

            }
            if (figure == 4)
            {
                field[y, x] = StoppedBl; field[y, x + 1] = StoppedBl;
                field[y + 1, x + 1] = StoppedBl;
                field[y + 2, x + 1] = StoppedBl;

                field[y + 2, x + 2] = StoppedBl;
            }

        }
        /// <summary>
        /// очищает поле
        /// </summary>
        /// <param name="field">массив поле </param>

        private void EraseField(int[,] field)
        {
            for (int i = 0; i < FieldSize; i++)
                for (int j = 0; j < FieldSize; j++)
                    if (field[i, j] == 1) field[i, j] = 0;
        }
        /// <summary>
        /// проверка может ли фигура двигаться вниз
        /// </summary>
        /// <param name="field">массив игрового поля</param>
        /// <param name="x">координата по горизонтали</param>
        /// <param name="y">координата по вретикали</param>
        /// <param name="figure">номер фигуры</param>
        /// <returns>возвращает true если фигура может двигаться вниз 
        /// возвращает false если фигура не может двигаться вниз</returns>

        private bool MoveDown(int[,] field, int x, int y, int figure)
        {
            if (turn != 0) return CanPlace(field, x, y + 1, figure, turn);

            if (figure == 1)
            {
                if (y + 1 >= 9) return false;
                if (field[y + 2, x] == StoppedBl || field[y + 2, x + 1] == StoppedBl) return false;
            }
            if (figure == 2)
            {
                if (y >= 9) return false;
                if (field[y + 1, x] == StoppedBl || field[y + 1, x + 1] == StoppedBl || field[y + 1, x + 2] == StoppedBl) return false;
            }
            if (figure == 3)
            {
                if (y + 1 >= 9) return false;
                if (field[y + 1, x] == StoppedBl || field[y + 1, x + 1] == 2 || field[y + 2, x + 2] == StoppedBl) return false;
            }
            if (figure == 4)
            {
                if (y + 2 >= 9) return false;
                if (field[y + 3, x + 1] == StoppedBl || field[y + 3, x + 2] == StoppedBl)
                    return false;
            }

            return true;
        }
       /// <summary>
       /// создает фигуру |
       /// </summary>
       /// <param name="field">массив поле</param>
       /// <param name="x">коор. по горизонтали</param>
       /// <param name="y">коор. по вертикали</param>
        private void SpawnPalka(int[,] field, int x, int y)
        {
            field[y, x] = MovingBl; field[y, x + 1] = MovingBl; field[y, x + 2] = MovingBl;
        }
        /// <summary>
        /// создает фигуру L
        /// </summary>
        /// <param name="field">массив поле</param>
        /// <param name="x">коор. по горизонтали</param>
        /// <param name="y">координата по вертикали</param>
        private void SpawnL(int[,] field, int x, int y)
        {
            field[y, x] = MovingBl; field[y, x + 1] = MovingBl; field[y, x + 2] = MovingBl;
            field[y + 1, x + 2] = 1;
        }
        /// <summary>
        /// создает квадрат
        /// </summary>
        /// <param name="field">массив поле</param>
        /// <param name="x">коор. по горизонтали</param>
        /// <param name="y">координата по вертикали</param>
        private void SpawnSquare(int[,] field, int x, int y)
        {
            field[y, x] = MovingBl; field[y, x + 1] = MovingBl;
            field[y + 1, x] = MovingBl; field[y + 1, x + 1] = MovingBl;
        }
        /// <summary>
        /// Возвращает координаты ячеек (относительно верхнего левого угла) для заданной фигуры и поворота.
        /// </summary>
        /// <param name="figure"></param>
        /// <param name="t"> тоже что и turn  угол разворота</param>
        /// <returns>двумерный массив координат ячеек</returns>
        private int[,] GetCells(int figure, int t)
        {

            if (figure == 1)
            {
                return new int[,] { { 0, 0 }, { 0, 1 }, { 1, 0 }, { 1, 1 } };
            }


            if (figure == 2)
            {
                if (t % 2 == 0)
                    return new int[,] { { 0, 0 }, { 0, 1 }, { 0, 2 } };
                else
                    return new int[,] { { 0, 0 }, { 1, 0 }, { 2, 0 } };
            }


            if (figure == 3)
            {

                if (t < 0) t = 3;
                if (t > 3) t = 0;

                if (t == 0) return new int[,] { { 0, 0 }, { 0, 1 }, { 0, 2 }, { 1, 2 } };
                if (t == 1) return new int[,] { { 0, 1 }, { 1, 1 }, { 2, 0 }, { 2, 1 } };
                if (t == 2) return new int[,] { { 0, 0 }, { 1, 0 }, { 1, 1 }, { 1, 2 } };
                return new int[,] { { 0, 0 }, { 0, 1 }, { 1, 0 }, { 2, 0 } };
            }
            if ((figure == 4))
            {

                if (t % 2 == 0) return new int[,] { { 0, 0 }, { 0, 1 }, { 1, 1 }, { 2, 1 }, { 2, 2 } };
                else
                    return new int[,] { { 0, 2 }, { 1, 0 }, { 1, 1 }, { 1, 2 }, { 2, 0 } };
            }

            return null;
        }
        /// <summary>
        /// Проверяет можно ли разместить фигуру в указанных координатах не выходя за границы и не пересекаясь с другими блоками.
        /// </summary>
        /// <returns>True если размещение возможно, иначе False.</returns>
        private bool CanPlace(int[,] field, int x, int y, int figure, int t)
        {
            int[,] cells = GetCells(figure, t);

            for (int i = 0; i < cells.GetLength(0); i++)
            {
                int rows = y + cells[i, 0];
                int columns = x + cells[i, 1];

                if (rows < 0 || rows >= FieldSize || columns < 0 || columns >= FieldSize) return false;
                if (field[rows, columns] == StoppedBl) return false;
            }
            return true;
        }
       /// <summary>
       /// отрисовывает фигуру с учетом разворота
       /// </summary>
       /// <param name="field">массив поле</param>
       /// <param name="x">коор. по горизонтали</param>
       /// <param name="y">коор. по вертикали</param>
       /// <param name="figure">номер фигуры</param>
        private void DrawCurrent(int[,] field, int x, int y, int figure)
        {
            int[,] cells = GetCells(figure, turn);

            for (int i = 0; i < cells.GetLength(0); i++)
                field[y + cells[i, 0], x + cells[i, 1]] = MovingBl;
        }
        /// <summary>
        ///  останавливает фигуру придавая ей значение 2
        /// </summary>
        /// <param name="field">массив поле</param>
        /// <param name="x">коор. по горизонтали</param>
        /// <param name="y">коор. по вертикали</param>
        /// <param name="figure">номер фигуры</param>

        private void StopCurrent(int[,] field, int x, int y, int figure)
        {
            int[,] cells = GetCells(figure, turn);

            for (int i = 0; i < cells.GetLength(0); i++)
                field[y + cells[i, 0], x + cells[i, 1]] = StoppedBl;
        }

        /// <summary>
        /// вращает фигуру по часовой или против если возможно
        /// </summary>
        /// <param name="field">массив поле</param>
        /// <param name="x">коор. по горизонтали</param>
        /// <param name="y">коор. по вертикали</param>
        /// <param name="figure">номер фигуры</param>
        /// <param name="clockwise">вращение по часовой стрелке
        /// true если можно false если нельзя</param>
        /// <returns>true если поворот выполнен false если нет</returns>
        private bool Rotate(int[,] field, ref int x, ref int y, int figure, bool clockwise)
        {
            if (figure == 1) return false;


            int newTurn;
            if (clockwise)
            {
                newTurn = turn + 1;
                if (newTurn > 3) newTurn = 0;
            }
            else
            {
                newTurn = turn - 1;
                if (newTurn < 0) newTurn = 3;
            }


            if (CanPlace(field, x, y, figure, newTurn))
            {
                turn = newTurn;

                EraseField(field);
                SpawnRandom(field, x, y, figure);
                return true;
            }


            return false;
        }
        /// <summary>
        /// выводит игровое поле в консоль
        /// </summary>
        /// <param name="field">поле</param>
        /// <param name="score">счет</param>
        private void Printfield(int[,] field, int score)
        {
            Console.WriteLine($"очков:{score}");
            for (int i = 0; i < FieldSize; i++)
            {
                Console.Write("||");
                for (int j = 0; j < FieldSize; j++)
                {
                    if (field[i, j] == 0) Console.Write(". ");
                    else if (field[i, j] == MovingBl) Console.Write("* ");
                    else Console.Write("# ");
                }
                Console.WriteLine("||");
            }
            Console.Write("||||||||||||||||||||||||");
        }
        /// <summary>
        /// стирает заполненную строчку
        /// </summary>
        /// <param name="field">поле</param>
        /// <returns>возвращает счетчик стертых линий для подсчета очков в конце иры</returns>
        private int ClearLines(int[,] field)
        {
            int counterScore = 0;
            for (int i = 9; i >= 0; i--)
            {
                int count = 0;
                for (int j = 0; j < FieldSize; j++)
                {
                    if (field[i, j] == StoppedBl) count++;
                }

                if (count == FieldSize)
                {
                    for (int j = 0; j < FieldSize; j++)
                        field[i, j] = 0;
                    for (int k = i; k > 0; k--)
                    {
                        for (int j = 0; j < FieldSize; j++)
                        {
                            field[k, j] = field[k - 1, j];
                        }
                    }
                    i++;
                    counterScore++;
                }
            }
            return counterScore;
        }
        /// <summary>
        /// запускает основной игрвой процесс тетриса 
        /// </summary>
        public void StartTetris()
        {
            int x, y;
            Random rnd = new Random();
            x = rnd.Next(0, 7);
            y = 0;
            int[,] field = new int[FieldSize, FieldSize];

            bool go = true;
            int score = 0;
            turn = 0;
            int figure = Random(rnd);
            //Console.CursorVisible = false;
            while (go)
            {
                Console.SetCursorPosition(0, 0);
                Console.SetCursorPosition(0, 0); Console.Clear();
                EraseField(field);
                SpawnRandom(field, x, y, figure);
                Printfield(field, score);
                HandleInput(field, ref x, ref y, figure, score);

                if (MoveDown(field, x, y, figure))
                {
                    y++;
                }
                else
                {
                    StopFigures(field, x, y, figure);
                    score += ClearLines(field) * FieldSize;

                    y = 0;
                    x = rnd.Next(0, 7);
                    figure = Random(rnd);
                    turn = 0;

                    if (field[0, x] == StoppedBl)
                    {
                        go = GameOver(score);
                    }
                }
            }
            Console.ReadKey();
        }

    }
}

