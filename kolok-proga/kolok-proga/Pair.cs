using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace kolok_proga
{
    public class Pair
    {
        public int Number { get; }
        public DayOfWeek Day { get; }
        public int Week { get; }
        public string Group { get; }
        public string Subject { get; }

        public Pair(int number, DayOfWeek day, int week, string group, string subject)
        {
            Number = number;
            Day = day;
            Week = week;
            Group = group;
            Subject = subject;
        }

        public override string ToString()
        {
            string dayRu;
            switch (Day)
            {
                case DayOfWeek.Monday: dayRu = "Понедельник"; break;
                case DayOfWeek.Tuesday: dayRu = "Вторник"; break;
                case DayOfWeek.Wednesday: dayRu = "Среда"; break;
                case DayOfWeek.Thursday: dayRu = "Четверг"; break;
                case DayOfWeek.Friday: dayRu = "Пятница"; break;
                case DayOfWeek.Saturday: dayRu = "Суббота"; break;
                case DayOfWeek.Sunday: dayRu = "Воскресенье"; break;
                default: dayRu = Day.ToString(); break;
            }

            return $"{dayRu} | {Number} пара | {Week} нед. | {Group} | {Subject}";
        }
    }
}
