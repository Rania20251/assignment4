using Assignment4.Abstract;
using Assignment4.Classes;

class Program
{
    static void Main()
    {
        Person[] people =
        {
            new Student(1, "Mohammad", 14, 5, 1000, 200),
            new Student(2, "Sereen", 16, 6, 1000, 200),

            new Teacher(3, "Mr. Adnan", 45, 20, 3000, 150, bonus: 500),
            new Teacher(4, "Ms. Maha", 35, 18, 3000, 150, deduction: 300)
        };

        foreach (Person person in people)
        {
            person.DisplayInfo();
        }
    }
}
