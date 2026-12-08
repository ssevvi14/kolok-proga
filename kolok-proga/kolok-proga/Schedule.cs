using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kolok_proga
{
    public class Schedule
    {
            private readonly List<Pair> pairs = new List<Pair>();

            public void Add(Pair pair)
            {
                pairs.Add(pair);
            }

            public List<Pair> Analize(Func<Pair, bool> filter)
            {
                List<Pair> result = new List<Pair>();

                foreach (Pair pair in pairs)
                {
                    if (filter != null && filter(pair))
                        result.Add(pair);
                }

                IComparer<Pair> comparer = Comparer<Pair>.Create(
                    (first, second) => first.Number.CompareTo(second.Number));
                result.Sort(comparer);

                return result;
            }

            public List<Pair> FilterGroupWeekDay(string group, DayOfWeek day, int? weekNumber = null)
            {
                return Analize(pair =>
                    pair.Group == group
                    && pair.Day == day
                    && (weekNumber == null || pair.Week == weekNumber));
            }

            public List<Pair> FilterDay(string group, DayOfWeek day, int pairNumber)
            {
                return Analize(pair =>
                    pair.Group == group
                    && pair.Day == day
                    && pair.Number == pairNumber);
        }
    }
}
