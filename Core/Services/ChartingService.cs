using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Typing_Test
{
    public class ChartingService
    {
        public static List<WPMCountGroup> GetWPMGroupChart(List<double> sourceListWPM, double minWPM, double maxWPM, double interval)
        {
            List<WPMCountGroup> WPMCountGroups = new List<WPMCountGroup>();

            for (double i = minWPM; i < maxWPM; i += interval)
            {
                WPMCountGroups.Add(new WPMCountGroup(sourceListWPM, i, i+interval));
            }
            return WPMCountGroups;
        }
    }

    public class WPMCountGroup
    {
        public string Range { get; set; }
        public int Count { get; set; }

        public WPMCountGroup(List<double> sourceListWPM, double From, double To)
        {
            Range = $"{From + 1}-{To}\n wpm";
            Count = sourceListWPM.Count(n => n >= From + 1 && n <= To);
        }
    }
}
