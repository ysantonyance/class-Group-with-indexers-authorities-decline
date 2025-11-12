using System.Runtime.CompilerServices;

namespace C__basics__classes__exceptions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Student student1 = new Student("John", "Doe", 1, 19);
                student1.AddGrade(12);
                student1.AddGrade(12);
                student1.AddGrade(12);

                Student student2 = new Student("Jane", "Doe", 2, 30);
                student2.AddGrade(2);
                student2.AddGrade(2);
                student2.AddGrade(2);

                List<Student> students = new List<Student> { student1, student2 };

                Group group1 = new Group(students, "P45", "C#", 1);
                group1.Print();

                Group group2 = new Group(group1);
                group2.Print();

                Student student3 = new Student("Bob", "Bobovich", 3, 42);
                student3.AddGrade(3);
                student3.AddGrade(3);
                student3.AddGrade(3);

                Student student4 = new Student("Bob", "Smith", 5, 23);
                student4.AddGrade(5);
                student4.AddGrade(5);
                student4.AddGrade(5);
                group1.AddStudent(student4);

                group1.AddStudent(student3);
                group1.Print();

                group1.TransferStudent(student3, group1, group2);
                group1.TransferStudent(student4, group1, group2);
                group2.Print();

                group1.WorstStudent();
                group1.FailedStudents();

                group2.WorstStudent();
                group2.FailedStudents();

                /*student1.AddGrade(50);*/

                /*Student BadStudent = new Student("", "Bad", -1);*/

                /////////////////////////////////////////////////////////////

                Student copycat1 = new Student("Yes", "No", 15, 16);
                copycat1.AddGrade(10);
                copycat1.AddGrade(11);

                Student copycat2 = new Student("No", "Yes", 16, 18);
                copycat2.AddGrade(10);
                copycat2.AddGrade(11);

                if (copycat1 == copycat2)
                {
                    Console.WriteLine("Students have the same average grade");
                }

                Student goodStudent = new Student("Good", "Student", 10, 17);
                goodStudent.AddGrade(8);
                goodStudent.AddGrade(9);

                Student averageStudent = new Student("Average", "Student", 11, 12);
                averageStudent.AddGrade(6);
                averageStudent.AddGrade(7);

                if (goodStudent)
                    Console.WriteLine($"{goodStudent} is a good student \navg: {goodStudent.GetAverageGrade()}");

                if (averageStudent)
                    Console.WriteLine($"{averageStudent} needs improvement \navg: {averageStudent.GetAverageGrade()}");

                Student anotherGood = new Student("Another", "Good", 12, 67);
                anotherGood.AddGrade(8);
                anotherGood.AddGrade(9);

                if (goodStudent == anotherGood)
                    Console.WriteLine($"Students have same average grade: {goodStudent.GetAverageGrade()}");

                Group smallGroup = new Group(new List<Student> { student1 }, "Small", "YesNo", 1);
                if (group1 != smallGroup)
                    Console.WriteLine("Groups have different amount of students");
                else
                    Console.WriteLine("Groups have the same amount of students");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Program error: {ex.Message}");
            }
            
        }
    }
}
