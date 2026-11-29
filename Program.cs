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

static void addCourse()
{
    //Ask for the course code.
    Console.WriteLine("Enter your Course Code here please. ");
    string courseCode = Console.ReadLine();

    //check if course code is empty or not
    if(courseCode is null)
    {
        Console.WriteLine("The Course Code cannot be empty");
        return;
    }

    //make sure no duplicates
    if (courseCode.Equals(courseCode))
    {
        Console.WriteLine("This Course Code already is taken.");
        return;
    }

    //Ask for the course name.
    Console.WriteLine("Enter Your Course Name here please. ");
    string courseName = Console.ReadLine();

    //checking if courses name is empty or not
    if(courseName is null)
    {
        Console.WriteLine("This Course name has to be filled in.");
        return;
    }
    //Ask for the number of credits.
    Console.WriteLine("Enter Number of Credits here please. ");
    //checking if they entered number of credits or not
    if(credits >= 1 || credits <= 6) 
    {
        Console.WriteLine("Credits must be a number between 1 and 6. ");
        return;
    }
    //Create a Course object using the constructor.
    Courses newCourse = new Courses(courseCode);
    //Add the course object to the courses List.
    courses.Add(newCourse);
    //Display a confirmation message.
    Console.WriteLine("This Course has been Added succssefully");
    //Example


    //Course added successfully!
    //Additional requirements:

    //Do not allow duplicate course codes.
    //Course code and course name cannot be empty.
    //Course credits must be a valid positive number between 1 and 6.

}
