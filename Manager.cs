using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp22
{
    public class Manager : Employee
    {
        public int TeamSize { get; set; }

        public Manager(string name, string position, decimal salary, DateTime hireDate, int teamSize)
            : base(name, position, salary, hireDate)
        {
            TeamSize = teamSize;
        }

        public void ConductMeeting()
        {
            Console.WriteLine($"{Name} (Менеджер) проводит собрание.");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Размер команды: {TeamSize}");
        }
    }
}