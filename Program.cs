using System;

namespace PracticalWork
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Тренажёр таблицы умножения ===");

            Random rnd = new Random();
            int totalQuestions = 5;
            int correct = 0;
            string again;
            do
            {
                correct = 0;
                
                for (int i = 0; i < totalQuestions; i++) 
                {
                    int a = rnd.Next(2, 10);
                    int b = rnd.Next(2, 10);
                    Console.WriteLine($"{a} x {b} = ?");
                    int answer;
                    bool isNumber = int.TryParse(Console.ReadLine(), out answer);
                    if (isNumber && answer == a*b)
                    {
                        correct++;
                        Console.WriteLine("Верно!");
                    }
                    else
                    {
                        Console.WriteLine($"Неверно! Правильный овтет: {a * b}");
                    }
               }

                int percent = correct * 100 / totalQuestions;
                Console.WriteLine();
                Console.WriteLine($"Правильных ответов: {correct} из {totalQuestions}");
                Console.WriteLine($"Процент успеха: {percent}%");

                if (correct == 5)
                    Console.WriteLine("Отлично!");
                else if (correct == 4)
                    Console.WriteLine("Хорошо");
                else if (correct == 3)
                    Console.WriteLine("Тренируйся");
                else
                    Console.WriteLine("Нужно повторить таблицу");

                Console.Write("\nСыграть ещё раз? (д/н): ");
                again = Console.ReadLine();

            } while (again == "д" || again == "Д");

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}