using Assignment4.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4.Classes
{
    
        public class Student : Person
        {
            private int registeredSubjects;
            private decimal baseFee;
            private decimal subjectFee;

            public Student(int id, string name, int age,
                           int registeredSubjects,
                           decimal baseFee,
                           decimal subjectFee)
                : base(id, name, age)
            {
                this.registeredSubjects = registeredSubjects;
                this.baseFee = baseFee;
                this.subjectFee = subjectFee;
            }

            public override decimal CalculateAmount()
            {
                return baseFee + (registeredSubjects * subjectFee);
            }

            public override void DisplayInfo()
            {
                base.DisplayInfo();
                Console.WriteLine($"Role: Student");
                Console.WriteLine($"Registered Subjects: {registeredSubjects}");
                Console.WriteLine($"Final Fees: {CalculateAmount()}");
                Console.WriteLine("--------------------------");
            }
        }

    }
