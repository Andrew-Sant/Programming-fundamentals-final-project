using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_2_Group_Project
{
    public class Courses
    {
        private string courseCode;
        private string courseName;
        private int credits;

        //public
        public string CourseCode
        {
            get { return courseCode; }
            set { courseCode = value; }
        }
        public string CourseName
        {
            get { return courseName; }
            set { courseName = value; }
        }
        public int Credits
        {
            get { return credits; }
            set {  credits = value; }
        }
        public void DisplayCourseInfo()
        {
            Console.WriteLine("CourseCode" +  courseCode);
            Console.WriteLine("Coursename" + courseName);
            Console.WriteLine("Credits" + credits);
        }
    }
}