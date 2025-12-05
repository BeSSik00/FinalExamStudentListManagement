using StudentsManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentebi
{
    public class Functions
    {
        //Function for adding student in list
        public void AddStudent(List<Student> students)
        {
            try
            {
                Console.WriteLine("Enter Student Name: ");
                string name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                    throw new Exception("Name must not be empty");

                Console.WriteLine("Enter Student Roll Number: ");
                if (!int.TryParse(Console.ReadLine(), out int rollNumber))
                    throw new Exception("Roll number must be a number");

                Console.WriteLine("Enter Student Grade A,B,C,D or F: ");
                char grade = char.ToUpper(Console.ReadKey().KeyChar);
                Console.WriteLine();

                if (!"ABCDF".Contains(grade))
                    throw new Exception("Invalid grade. Use only A,B,C,D or F");

                // Same roll number check
                if (students.Exists(s => s.RollNumber == rollNumber))
                    throw new Exception("Student with this roll number already exists");

                students.Add(new Student(name, rollNumber, grade));

                Console.WriteLine("Student added successfully");
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }

        //Function for finding student in List
        public void FindStudent(List<Student> students, int rollNumber)
        {
            try
            {
                if (students == null || students.Count == 0)
                    throw new Exception("Student list is empty");

                Console.WriteLine("Enter Student Roll Number To Find:");

                if (!int.TryParse(Console.ReadLine(), out int findRoll))
                    throw new Exception("Roll Number must be a valid number");

                Student found = students.FirstOrDefault(s => s.RollNumber == findRoll);

                if (found == null)
                    throw new Exception("Student not found");

                Console.WriteLine($"Found student with Roll Number: {found.RollNumber}, Name: {found.Name}, Grade: {found.Grade}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        //Function for deleting student in List
        public void DeleteStudent(List<Student> students, int rollNumber)
        {
            try
            {
                if (students == null || students.Count == 0)
                    throw new Exception("Student list is empty");

                Console.WriteLine("Enter Student Roll Number which you want to delete: ");

                if (!int.TryParse(Console.ReadLine(), out int delRoll))
                    throw new Exception("Roll Number must be a valid number");

                //to show correct number in console
                int finDelRoll = delRoll - 1;

                Student delFound = students.FirstOrDefault(stud => stud.RollNumber == delRoll);

                if (delFound == null)
                    throw new Exception("Student with this Roll Number was not found");

                students.Remove(delFound);

                Console.WriteLine($"Deleted: Roll Number: {delFound.RollNumber}, Name: {delFound.Name}, Grade: {delFound.Grade}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        //Function for change student grade in List
        public void ChangeGrade(List<Student> students, int rollNumber)
        {
            try
            {
                if (students == null || students.Count == 0)
                    throw new Exception("Student list is empty");

                Console.WriteLine("Enter Student Roll Number To Change Grade: ");

                if (!int.TryParse(Console.ReadLine(), out int changeGradeRoll))
                    throw new Exception("Roll Number must be a valid number");

                //to show correct number in console
                int finChangeGradeRoll = changeGradeRoll - 1;

                Student changeFound = students.FirstOrDefault(stud => stud.RollNumber == changeGradeRoll);

                if (changeFound == null)
                    throw new Exception("Student not found");

                Console.WriteLine($"Found student with Roll Number: {changeFound.RollNumber}, Name: {changeFound.Name}, Grade: {changeFound.Grade}");
                Console.WriteLine("Please enter new Grade (A,B,C,D or F): ");

                char newGrade = char.ToUpper(Console.ReadKey().KeyChar);
                Console.WriteLine();

                if (!"ABCDF".Contains(newGrade))
                    throw new Exception("Invalid grade. Use only A,B,C,D or F");

                changeFound.Grade = newGrade;

                Console.WriteLine("Student Grade updated successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
