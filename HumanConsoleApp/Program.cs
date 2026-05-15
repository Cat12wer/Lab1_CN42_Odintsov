using System;
using HumanLibrary;

namespace HumanConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Student student = new Student(20, "Чоловіча", 1.85, 80, "Українець", "Християнство",
                                          "Програміст", "АВ123456", "КС-21", "КН-202");
            Employee employee = new Employee(35, "Жіноча", 1.65, 55, "Українка", "Немає",
                                             "Менеджер", "СВ987654", "Відділ кадрів", "Старший менеджер");

            Console.WriteLine("--- Дані про студентів та працівників ---");
            Console.WriteLine(student.GetInfo());
            Console.WriteLine(employee.GetInfo());

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}