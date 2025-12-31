using Assignment4.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4.Classes
{
    class Teacher : Person
    {
        private int teachingHours;
        private decimal baseSalary;
        private decimal hourlyRate;
        private decimal bonus;
        private decimal deduction;

        public Teacher(int id, string name, int age,
                       int teachingHours,
                       decimal baseSalary,
                       decimal hourlyRate,
                       decimal bonus = 0,
                       decimal deduction = 0)
            : base(id, name, age)
        {
            this.teachingHours = teachingHours;
            this.baseSalary = baseSalary;
            this.hourlyRate = hourlyRate;
            this.bonus = bonus;
            this.deduction = deduction;
        }

        public override decimal CalculateAmount()
        {
            return baseSalary + (teachingHours * hourlyRate) + bonus - deduction;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Role: Teacher");
            Console.WriteLine($"Teaching Hours: {teachingHours}");
            Console.WriteLine($"Final Salary: {CalculateAmount()}");
            Console.WriteLine("--------------------------");
        }
    }

}
