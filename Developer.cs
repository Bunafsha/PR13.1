using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp22
{
    public class Developer : Employee
    {
        public string ProgrammingLanguage { get; set; }

        public Developer(string name, string position, decimal salary, DateTime hireDate, string programmingLanguage)
            : base(name, position, salary, hireDate)
        {
            ProgrammingLanguage = programmingLanguage;
        }

        public void WriteCode()
        {
            Console.WriteLine($"{Name} (Разработчик) пишет код на {ProgrammingLanguage}.");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Язык программирования: {ProgrammingLanguage}");
        }
    }
}
