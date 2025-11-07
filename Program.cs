using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp22
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Создаем экземпляры различных типов сотрудников
            Employee employee1 = new Employee("Петр Петров", "Специалист", 60000, new DateTime(2022, 5, 15));
            Manager manager1 = new Manager("Елена Сидорова", "Руководитель отдела", 85000, new DateTime(2020, 1, 10), 10);
            Developer developer1 = new Developer("Иван Иванов", "Программист", 80000, new DateTime(2021, 8, 20), "C#");
            Director director1 = new Director("Ирина Кузнецова", "Генеральный директор", 120000, new DateTime(2018, 3, 1), "Общее управление");

            // Отображаем информацию о сотрудниках
            Console.WriteLine("Информация о сотрудниках");
            employee1.DisplayInfo();
            Console.WriteLine();

            manager1.DisplayInfo();
            manager1.ConductMeeting();
            Console.WriteLine();

            developer1.DisplayInfo();
            developer1.WriteCode();
            Console.WriteLine();

            director1.DisplayInfo();
            director1.ApproveBudget();
            Console.WriteLine();
        }
    }
}
