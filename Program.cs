using System;
using System.Collections.Generic;
using System.Text;
using Assignment_2_Group_Project;

List<Student> students = new List<Student>();
List<Course> courses = new List<Course>();


//When the user selects option 1, the application should:
static void registeraStudent()
{
    //Ask the user to enter a Student ID.
    //Ask for the student's full name.
    //Ask for the student's email address.
    //Ask for the program name.
    Console.WriteLine("Enter Your Student ID please. ");
    Console.WriteLine("Enter Your full Student Name please. ");
    Console.WriteLine("Enter Your Student Email here please. ");
    Console.WriteLine("Enter your Program Name Here please. ");

    //Create a new Student object using the constructor.
    Student newstudent = new Student();

    //Add the object to the students List.
    students.Add(newstudent);
    //Display a confirmation message.
    Console.WriteLine("This Student has been successfully registered into the course.");
}
