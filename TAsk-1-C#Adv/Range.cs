using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TAsk_1_C_Adv
{

    internal class Range<T> where T : IComparable<T>
    {
        public T Min { get; set; }
        public T Max { get; set; }

        public Range(T min, T max)
        {
            Min = min;
            Max = max;
        }

        public bool IsInRange(T value)
        {
            return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
        }


        public int CompareTo(Range<T>? other)
        {
            if (other == null)
                return 1;

            int minComparison = this.Min.CompareTo(other.Min);
            if (minComparison != 0)
                return minComparison;

            return this.Max.CompareTo(other.Max);
        }


        public double Length()
        {
           
            double max = Convert.ToDouble(Max);
            double min = Convert.ToDouble(Min);
            return max - min;
        }
    }

    }



