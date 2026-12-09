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

// ===== STEP 7: Enroll Student in a Course =====
static void EnrollStudent(List<Student> students, List<Courses> courses)
{
    int id = ReadInt("Enter Student ID: ");
    Student? student = students.Find(s => s.StudentID == id);
    if (student == null)
    {
        Console.WriteLine("Student not found.");
        return;
    }

    string code = ReadNonEmpty("Enter Course Code: ", "course code");
    Courses? course = courses.Find(c => c.CourseCode.Equals(code, StringComparison.OrdinalIgnoreCase));
    if (course == null)
    {
        Console.WriteLine("Course not found.");
        return;
    }

    if (student.RegisteredCourses.Contains(course.CourseCode))
    {
        Console.WriteLine(student.StudentName + " is already enrolled in " + course.CourseName + ".");
        return;
    }

    student.EnrollInCourse(course.CourseCode);
    Console.WriteLine(student.StudentName + " successfully enrolled in " + course.CourseName + "!");
}

// ===== STEP 8: Display All Students =====
static void DisplayAllStudents(List<Student> students, List<Courses> courses)
{
    if (students.Count == 0)
    {
        Console.WriteLine("No students have been registered yet.");
        return;
    }

    foreach (Student s in students)
    {
        Console.WriteLine();
        s.DisplayStudentInfo();
        Console.WriteLine("Registered Courses:");
        if (s.RegisteredCourses.Count == 0)
            Console.WriteLine("- None");
        else
            foreach (string code in s.RegisteredCourses)
                Console.WriteLine("- " + GetCourseLabel(courses, code));
    }
}

// ===== STEP 9: Display All Courses =====
static void DisplayAllCourses(List<Courses> courses)
{
    if (courses.Count == 0)
    {
        Console.WriteLine("No courses have been added yet.");
        return;
    }

    foreach (Courses c in courses)
        c.DisplayCourseInfo();
}

// ===== STEP 10: Registration Report (StringBuilder) =====
static void GenerateReport(List<Student> students, List<Courses> courses)
{
    if (students.Count == 0)
    {
        Console.WriteLine("No students have been registered yet, so there is no report to show.");
        return;
    }

    StringBuilder sb = new StringBuilder();
    string thick = new string('=', 40);
    string thin = new string('-', 40);

    sb.AppendLine(thick);
    sb.AppendLine("       STUDENT REGISTRATION REPORT");
    sb.AppendLine(thick);

    for (int i = 0; i < students.Count; i++)
    {
        Student s = students[i];
        sb.AppendLine();
        sb.AppendLine("Student ID: " + s.StudentID);
        sb.AppendLine("Name: " + s.StudentName);
        sb.AppendLine("Email: " + s.Email);
        sb.AppendLine("Program: " + s.ProgramName);
        sb.AppendLine();
        sb.AppendLine("Registered Courses:");

        if (s.RegisteredCourses.Count == 0)
            sb.AppendLine("- None");
        else
            foreach (string code in s.RegisteredCourses)
                sb.AppendLine("- " + GetCourseLabel(courses, code));

        sb.AppendLine();
        if (i < students.Count - 1)
            sb.AppendLine(thin);
    }

    sb.AppendLine(thick);
    Console.WriteLine(sb.ToString());
}

static string GetCourseLabel(List<Courses> courses, string code)
{
    Courses? c = courses.Find(x => x.CourseCode == code);
    if (c == null) return code;
    return c.CourseCode + " - " + c.CourseName;
}

// ===== STEP 11: Exception Handling =====
static int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        try
        {
            return int.Parse(input!);
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: please enter a valid number.");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Error: that number is too large.");
        }
        catch (ArgumentNullException)
        {
            Console.WriteLine("Error: input cannot be empty.");
        }
    }
}

static string ReadNonEmpty(string prompt, string fieldName)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input))
            return input.Trim();
        Console.WriteLine("Error: " + fieldName + " cannot be empty. Please enter a valid " + fieldName + ".");
    }
}

// ===== STEP 12: Main Menu =====
static void RunMenu(List<Student> students, List<Courses> courses)
{
    bool running = true;

    while (running)
    {
        Console.WriteLine("========================================");
        Console.WriteLine(" STUDENT REGISTRATION SYSTEM");
        Console.WriteLine("========================================");
        Console.WriteLine();
        Console.WriteLine("1. Register a Student");
        Console.WriteLine("2. Add a Course");
        Console.WriteLine("3. Enroll Student in a Course");
        Console.WriteLine("4. Display All Students");
        Console.WriteLine("5. Display All Courses");
        Console.WriteLine("6. Generate Student Registration Report");
        Console.WriteLine("7. Exit");
        Console.WriteLine();
        Console.Write("Enter your choice: ");
        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1": registeraStudent(); break;
            case "2": addCourse(); break;
            case "3": EnrollStudent(students, courses); break;
            case "4": DisplayAllStudents(students, courses); break;
            case "5": DisplayAllCourses(courses); break;
            case "6": GenerateReport(students, courses); break;
            case "7":
                Console.WriteLine("Thank you for using the Student Registration System!");
                Console.WriteLine("Goodbye!");
                running = false;
                break;
            default:
                Console.WriteLine("Invalid choice. Please enter a number from 1 to 7.");
                break;
        }
        Console.WriteLine();
    }
}
