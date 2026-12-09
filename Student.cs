using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_2_Group_Project
{
    public class Student
    {
        private int studentID;
        private string studentName;
        private string email;
        private string programName;
        private List<string>registeredCourses = new List<string>();

        //public 
        public int StudentID {
            get { return studentID; }
            set { studentID = value; } 
        }
        public string StudentName
        {
            get { return studentName; }
            set { studentName = value; }
        }
        public string Email
        {
            get { return email; }
            set { email = value; }
        }
        public string ProgramName
        {
            get { return programName; }
            set { programName = value; }
        }

        public List<string> RegisteredCourses = new List<string>();
        public void DisplayStudentInfo()
        {
            Console.WriteLine("StudentID" + studentID);
            Console.WriteLine("StudentName" + studentName);
            Console.WriteLine("Email" + Email);
            Console.WriteLine("ProgramName" + programName);
        }
        public void EnrollInCourse()
        {

        }
    }
}
