using Company;
using Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_company
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Comdetails com = new Comdetails();
            Empdetails emp = new Empdetails();

            Console.WriteLine("Company Name: " + com.companyName);
            Console.WriteLine("Company Address: " + com.companyAddress);
            Console.WriteLine("Company Phone: " + com.companyPhone);
            Console.WriteLine("======================================");
            Console.WriteLine("Employee Id: " + emp.empId);
            Console.WriteLine("Employee Name: " + emp.empName);
            Console.WriteLine("Employee Salary: " + emp.salary);
        }
    }
}
