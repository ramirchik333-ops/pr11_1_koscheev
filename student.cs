using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace пр11_1_кощеев
{
    class student
    {
        public string name;
        public int rost;
        private double ves;
        public double eda;
        public void Setstartves(double startves)
        {
            ves = startves;
        }
        public void Seteat(double eda)
        {
            ves += eda;
        }
        public double GetVes()
        {
            return ves;
        }
    }
}
