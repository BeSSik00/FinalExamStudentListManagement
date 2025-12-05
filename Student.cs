using System;
using System.Collections.Generic;
using System.Text;

namespace StudentsManagement
{
    //Class for student
    public class Student
    {
        public string Name { get; set; }
        public int RollNumber { get; set; }
        public char Grade { get; set; }

        public Student(string name, int rollNumber, char grade)
        {
            Name = name;
            RollNumber = rollNumber;
            Grade = grade;
        }


    }
}