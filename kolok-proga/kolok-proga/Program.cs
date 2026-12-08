using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kolok_proga
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Schedule schedule = new Schedule();


            schedule.Add(new Pair(1, DayOfWeek.Monday, 2, "ПМИ-21", "Физика"));
            schedule.Add(new Pair(2, DayOfWeek.Monday, 1, "ПМИ-21", "Математический анализ"));

            schedule.Add(new Pair(1, DayOfWeek.Monday, 1, "ПМИ-22", "Алгебра"));
            schedule.Add(new Pair(3, DayOfWeek.Monday, 1, "ПМИ-22", "Английский язык"));

            schedule.Add(new Pair(3, DayOfWeek.Tuesday, 1, "ПМИ-21", "Программирование"));
            schedule.Add(new Pair(1, DayOfWeek.Tuesday, 1, "ПМИ-21", "Геометрия"));
            schedule.Add(new Pair(2, DayOfWeek.Tuesday, 2, "ПМИ-21", "Веб-разработка"));

            schedule.Add(new Pair(2, DayOfWeek.Tuesday, 2, "ПМИ-22", "Дискретная математика"));

            schedule.Add(new Pair(2, DayOfWeek.Wednesday, 1, "ПМИ-21", "Базы данных"));
            schedule.Add(new Pair(1, DayOfWeek.Wednesday, 2, "ПМИ-21", "Структуры данных"));

            schedule.Add(new Pair(1, DayOfWeek.Wednesday, 1, "ПМИ-22", "Теория вероятностей"));
            schedule.Add(new Pair(3, DayOfWeek.Wednesday, 2, "ПМИ-22", "Философия"));

            schedule.Add(new Pair(1, DayOfWeek.Thursday, 1, "ПМИ-21", "Физика")); 
            schedule.Add(new Pair(3, DayOfWeek.Thursday, 2, "ПМИ-21", "Теория игр"));
            schedule.Add(new Pair(2, DayOfWeek.Thursday, 1, "ПМИ-22", "Программирование")); 

            schedule.Add(new Pair(2, DayOfWeek.Friday, 1, "ПМИ-21", "Математический анализ")); 
            schedule.Add(new Pair(1, DayOfWeek.Friday, 1, "ПМИ-22", "История")); 
            schedule.Add(new Pair(1, DayOfWeek.Friday, 2, "ПМИ-22", "Основы всех основ"));

            Console.WriteLine("Введите название группы (ПМИ-21 или ПМИ-22):");
            string groupInput = Console.ReadLine();

            Console.WriteLine("Введите день недели:");
            string dayInput = Console.ReadLine();

            DayOfWeek? selectedDay = ParseDayOfWeek(dayInput);

            if (selectedDay != null)
            {
                Console.WriteLine($"\nРасписание для группы {groupInput} на {dayInput}:");

                List<Pair> result = schedule.FilterGroupWeekDay(groupInput, selectedDay.Value);

                if (result.Count == 0)
                {
                    Console.WriteLine("Пар не найдено.");
                }
                else
                {
                    foreach (Pair pair in result)
                    {
                        Console.WriteLine(pair);
                    }
                }
            }

            else
            {
                Console.WriteLine("\nОшибка: не удалось распознать день недели. Проверьте орфографию.");
            }
        }

        private static DayOfWeek? ParseDayOfWeek(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            string lowerInput = input.Trim().ToLower();

            switch (lowerInput)
            {
                case "понедельник": return DayOfWeek.Monday;
                case "вторник": return DayOfWeek.Tuesday;
                case "среда": return DayOfWeek.Wednesday;
                case "четверг": return DayOfWeek.Thursday;
                case "пятница": return DayOfWeek.Friday;
                case "суббота": return DayOfWeek.Saturday;
                case "воскресенье": return DayOfWeek.Sunday;
                default: return null;
            }
        }
    }
}
