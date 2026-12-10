using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace практическая_9
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string again;
            do
            {
                try
                {
                    Console.BackgroundColor = ConsoleColor.Blue;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.Clear();

                    Console.WriteLine("Здравствуй пользователь!!!");
                    Console.WriteLine("Это практическая работа № 9.");
                    double[] A = new double[15];
                    int i = 0, count = 0, imin = 0;
                    double sum = 0;
                    bool err;

                    while (i < 15)
                    {
                        err = false;
                        Console.Write("Введите " + i + " элемент массива: ");
                        try
                        {
                            A[i] = Convert.ToInt32(Console.ReadLine());
                        }
                        catch (FormatException fEx)
                        {
                            err = true;
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Возникла ошибка: " + fEx.Message);
                            Console.ForegroundColor = ConsoleColor.Black;
                        }
                        catch (OverflowException oEx)
                        {
                            err = true;
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Возникла ошибка: " + oEx.Message);
                            Console.ForegroundColor = ConsoleColor.Black;
                        }

                        if (!err) i++;
                    }
                    for (i = 0; i < 15; i++)
                    {
                        if (A[i] < 0) count++;
                        if (A[i] < A[imin]) imin = i;
                    }

                    for (i = imin + 1; i < 15; i++)
                        sum += Math.Abs(A[i]);
                Console.WriteLine("Отрицательных элементов: " + count);
                Console.WriteLine("Сумма модулей после минимального: " + sum);
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Возникла ошибка: " + ex.Message);
                    Console.ForegroundColor = ConsoleColor.Black;
                }
                Console.Write("Повторить? (да/нет): ");
                again = Console.ReadLine();
            } while (again == "да");
        }
    }
}