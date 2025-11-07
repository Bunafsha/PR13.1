using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp22
{
    public class Director : Employee
    {
        public string Department { get; set; }

        public Director(string name, string position, decimal salary, DateTime hireDate, string department)
            : base(name, position, salary, hireDate)
        {
            Department = department;
        }

        public void ApproveBudget()
        {
            Console.WriteLine($"{Name} (Директор) утверждает бюджет.");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Отдел: {Department}");
        }
    }
}