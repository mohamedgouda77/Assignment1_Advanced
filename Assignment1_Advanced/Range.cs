using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1_Advanced
{
    public class Range<T> where T: IComparable<T>
    {
        public T Minimum { get; set; }
        public T Maximum { get; set; }

        public Range(T minimum, T maximum)
        {
            Minimum = minimum;
            Maximum = maximum;
        }
        public bool IsRange(T? value)
        {
            return value?.CompareTo(Minimum) >= 0 && value?.CompareTo(Maximum) <= 0;
        }

        public double Length()
        {
           dynamic min = Minimum;
           dynamic max = Maximum;

             return max - min;
        }
    }
}
