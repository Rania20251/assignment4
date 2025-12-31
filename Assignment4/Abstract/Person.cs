using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4.Abstract
{
    public abstract  class Person
    {
        
            public int Id { get; }
            public string Name { get; }
            public int Age { get; }

            protected Person(int id, string name, int age)
            {
                Id = id;
                Name = name;
                Age = age;
            }

         
            public abstract decimal CalculateAmount();

            public virtual void DisplayInfo()
            {
                Console.WriteLine($"ID: {Id}, Name: {Name}, Age: {Age}");
            }
        }

    }

