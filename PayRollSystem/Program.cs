using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayRollSystem
{
    //Simple class to hold employee data for easy sorting and storage
    public class Employee
    {
        public string Name {  get; set; }
        public string Department { get; set; }
        public double NetSalary { get; set; }
        public string Performance { get; set; }
    }
    internal class Program
    {
        static double GetValidDouble(string prompt, bool mustBePositive)
        {
            double value;
            do
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out value))
                {
                    if (mustBePositive && value <= 0)
                    {
                        Console.WriteLine("Value must be greater than 0. Try again.");
                        continue;
                    }
                    return value;
                }
                Console.WriteLine("Invalid number.Try again.");
            } while (true); 
        }
        static void Main(string[] args)
        {
            Console.WriteLine("****************Employee Payroll & Performance System*******");

            //Prompt for number of employees
            Console.Write("Enter the number of employees: ");
            if (!int.TryParse(Console.ReadLine(), out int numEmployees) || numEmployees <= 0)
            {
                Console.WriteLine("Invalid input. Uisng default of 3 employees. ");
                numEmployees = 3; 
            }

            //Dynamic storage using List
            var employees = new List<Employee>();

            //Accpeting employee data dynamically
            for (int i = 0; i < numEmployees; i++)
            {
                Console.WriteLine($"\nEmployee Details {i + 1}");

                Console.Write("Enter Employee Name: ");
                string name = Console.ReadLine();

                Console.Write("Enter Employee Department: ");
                string dept = Console.ReadLine();

                //Validate and get hours worked (>0)
                double hoursWorked = GetValidDouble("Enter Hours Worked: ", mustBePositive: true);

                //Validate and get hoirly rate (>0)
                double hourlyRate = GetValidDouble("Enter Hourly Rate: ", mustBePositive: true);

                //Calcuations
                double grossSalary = hoursWorked * hourlyRate;
                double tax = grossSalary * 0.10;
                double netSalary = grossSalary - tax;

                //Perfromance
                Console.Write("Enter performance score (1-100): ");
                if (!int.TryParse(Console.ReadLine(), out int score) || score < 1 || score > 100)
                    score = 0;

                String performance = score >= 85 ? "Excellent"
                    : score >= 70 ? "Good"
                    : score >= 50 ? "Average"
                    : "Poor"; 

                //Bonus 
                if (performance == "Excellent")
                {
                    netSalary += 5000;
                    Console.WriteLine("Excellent! Adding N5000 bonus. ");
                }

                //Skip very poor
                if (score < 40)
                {
                    Console.WriteLine("Very Poor Performance - skipping summary. ");
                    continue;
                }

                //Store
                employees.Add(new Employee
                {
                    Name = name,
                    Department = dept,
                    NetSalary = netSalary,
                    Performance = performance
                });

                //Indidual report

                Console.WriteLine("\n*********Employee Payroll Summary Report*************");
                Console.WriteLine($"Employee Name: {name}");
                Console.WriteLine($"Department: {dept}");
                Console.WriteLine($"Gross Salary: N{grossSalary}");
                Console.WriteLine($"Tax (10%): N{tax}");
                Console.WriteLine($"Net Salary: N{netSalary}");
                Console.WriteLine($"Performance: {performance}");
            }
            //Sorted net Salary report
            Console.WriteLine("\n\n***************Net Salary Report (Desending)*************");
            var sorted = employees.OrderByDescending(e => e.NetSalary).ToList();
            foreach (var e in sorted)
            {
                Console.WriteLine($"{e.Name} - Net Salary: N{e.NetSalary} ({e.Performance})");
            }
            Console.WriteLine("******End of Report********");
            Console.WriteLine("Press any key to exit....");
            Console.ReadKey();
        }
    }
}
