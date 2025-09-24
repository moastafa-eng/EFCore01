using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_Assignment.Entities
{
    internal class Instructor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Bounus { get; set; }
        public double Salary { get; set;  }
        public string Address { get; set; }
        public DateTime HourRate { get; set; }


    }
}
