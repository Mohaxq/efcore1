using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace efcoreITI.models
{
    internal class Instructors
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public double Bonus { get; set; }
        public double Salary { get; set; }
        public int Hour_rate { get; set; }
        public int Dep_id { get; set; }
    }
}
