using Studentebi;
using StudentsManagement;
using System.Diagnostics;
using System.Xml.Linq;

class Program
{
    static void Main(string[] args)
    {
        //Students list
        List<Student> studentList = new List<Student>();
        //Default List members for start
        studentList.Add(new Student("Beso", 1, 'A'));
        studentList.Add(new Student("Emzar", 2, 'A'));

        //Varieble for menu choice
        int menuChoice;

        do
        {
            //Default value, Do Not Delete!
            int rollNumber = 0;

            //Object for Functions Class, methods below are situated in Function class
            Functions functions = new Functions();

            //The Menu
            Console.WriteLine("1.Show student list");
            Console.WriteLine("2.Add student");
            Console.WriteLine("3.Find student");
            Console.WriteLine("4.Delete student");
            Console.WriteLine("5.Change student grade");
            Console.WriteLine("6.Exit");

            Console.WriteLine("\nPlease choose action from menu by typing number from 1 to 6");
            //Menu variable user input
            menuChoice = Convert.ToInt32(Console.ReadLine());
            switch (menuChoice)
            {
                case 1:
                    foreach(Student student in studentList)
                    {
                        Console.WriteLine($"Name -- {student.Name}, Roll Number -- {student.RollNumber}, Grade -- {student.Grade} ");
                    }
                    break;
                case 2:
                    functions.AddStudent(studentList);
                    break;
                case 3:
                    functions.FindStudent(studentList, rollNumber);
                    break;
                case 4:
                    functions.DeleteStudent(studentList, rollNumber);
                    break;
                case 5:
                    functions.ChangeGrade(studentList, rollNumber);
                    break;
                case 6:
                    Console.WriteLine("Program Closed");
                    Environment.Exit(0);
                    break;
            }

        } while (menuChoice != 6);
                               
    }

}
    

