using System.Security.Cryptography;

namespace Task_3
{
    class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public List<Course> Courses { get; set; } = new List<Course>();
        public Student(int studentId, string name, int age)
        {
            StudentId = studentId;
            Name = name;
            Age = age;
            Courses = new List<Course>();
        }
        public bool Enroll(Course course)
        {
            if (course != null)
            {
                Courses.Add(course);
                return true;
            }
            return false;
        }
        public string PrintDetails()
        {
            return $"Student ID: {StudentId}, Name: {Name}, Age: {Age}, Total Enrolled Courses: {Courses.Count}";
        }
    }
    class Instructor
    {
        public int InstructorId { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }

        public Instructor(int id, string name, string specialization)
        {
            InstructorId = id;
            Name = name;
            Specialization = specialization;
        }

        public string PrintDetails()
        {
            return $"Instructor ID: {InstructorId}, Name: {Name}, Specialization: {Specialization}";
        }

    }


    class Course
    {


        public int CourseId { get; set; }
        public string Title { get; set; }
        public Instructor Instructor { get; set; }

        public Course(int courseId, string title, Instructor instructor)
        {
            CourseId = courseId;
            Title = title;
            Instructor = instructor;
        }

        public string PrintDetails()
        {
            string instructorName;


            if (Instructor != null)
            {
                instructorName = Instructor.Name;
            }
            else
            {
                instructorName = "No Instructor Assigned";
            }


            return $"Course ID: {CourseId} | Title: {Title} | Instructor: {instructorName}";
        }


    }
    class StudentManager {

        public List<Student> Students { get; set; } = new List<Student>();
        public List<Course> Courses { get; set; } = new List<Course>();
        public List<Instructor> Instructors { get; set; } = new List<Instructor>();

        public bool AddStudent(Student student) {

            if (student != null)
            {
                Students.Add(student);
                return true;
            }
            return false;
        }

        public bool AddCourse(Course course)
        {
            if (course != null)
            {
                Courses.Add(course);
                return true;
            }
            return false;
        }

        public bool AddInstructor(Instructor instructor)
        {
            if (instructor != null)
            {
                Instructors.Add(instructor);
                return true;
            }
            return false;
        }
        public Student FindStudent(int studentId)
        {
            for (int i = 0; i < Students.Count; i++)
            {
                if (Students[i].StudentId == studentId)
                {
                    return Students[i];
                }


            }
            return null;
        }

        public Course FindCourse(int courseId)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].CourseId == courseId)
                {
                    return Courses[i];
                }
            }

            return null;

        }
        public Instructor FindInstructor(int instructorId)

        { for (int i = 0; i < Instructors.Count; i++)
            {
                if (Instructors[i].InstructorId == instructorId)
                {
                    return Instructors[i];
                }

            }
            return null;
        }

        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            Student student = FindStudent(studentId);
            Course course = FindCourse(courseId);

            if (student != null && course != null)
            {
                return student.Enroll(course);
            }
            return false;
        }

        public bool IsStudentEnrolled(int studentId, int courseId)
        {
            
            Student student = FindStudent(studentId);

            
            if (student != null)
            {
             
                for (int i = 0; i < student.Courses.Count; i++)
                {
                   
                    if (student.Courses[i].CourseId == courseId)
                    {
                        return true;
                    }
                }
            }

          
            return false;
        }
        public string GetInstructorNameByCourseName(string courseName)
        {
         
            for (int i = 0; i < Courses.Count; i++)
            {
                
                if (Courses[i].Title == courseName)
                {
                   
                    return Courses[i].Instructor.Name;
                }
            }

            
            return "Course not found";
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            StudentManager manager = new StudentManager();
            bool running = true;
            while (running) {
                Console.WriteLine("\n--- Student Management System ---");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Add Instructor");
                Console.WriteLine("3. Add Course");
                Console.WriteLine("4. Enroll Student in Course");
                Console.WriteLine("5. Show All Students");
                Console.WriteLine("6. Show All Courses");
                Console.WriteLine("7. Show All Instructors");
                Console.WriteLine("8. Find Student by ID");
                Console.WriteLine("9. Find Course by ID");
                Console.WriteLine("10. Exit");
                Console.WriteLine("11. Check if Student Enrolled");
                Console.WriteLine("12. Get Instructor Name by Course");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine();
                switch (choice) {

                    case "1":
                        
                            Console.Write("Enter student ID :");
                            int sId = Convert.ToInt32(Console.ReadLine());

                            Console.Write("Enter Name: ");
                            string sName = Console.ReadLine();

                            Console.Write("Enter Age: ");
                            int age = Convert.ToInt32(Console.ReadLine());

                            manager.AddStudent(new Student(sId, sName, age));
                            Console.WriteLine("Student added successfully!");
                            break;

                            case "2":
                                Console.Write("Enter Instructor ID: ");
                                int iId = Convert.ToInt32(Console.ReadLine());
                                Console.Write("Enter Name: ");
                                string iName = Console.ReadLine();
                                Console.Write("Enter Specialization: ");
                                string spec = Console.ReadLine();

                                manager.AddInstructor(new Instructor(iId, iName, spec));
                                Console.WriteLine("Instructor added successfully!");
                                break;

                    case "3":
                        Console.Write("Enter Course ID: ");
                        int cId = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter Course Title: ");
                        string title = Console.ReadLine();
                        Console.Write("Enter Instructor ID for this course: ");
                        int instId = Convert.ToInt32(Console.ReadLine());

                        Instructor inst = manager.FindInstructor(instId);
                        if (inst != null)
                        {
                            manager.AddCourse(new Course(cId, title, inst));
                            Console.WriteLine("Course added successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Instructor not found!");
                        }
                        break;

                    case "4":
                        Console.Write("Enter Student ID: ");
                        int studId = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter Course ID: ");
                        int crsId = Convert.ToInt32(Console.ReadLine());

                        if (manager.EnrollStudentInCourse(studId, crsId))
                            Console.WriteLine("Enrolled successfully!");
                        else
                            Console.WriteLine("Enrollment failed!");
                        break;

                    case "5":
                        for (int i = 0; i < manager.Students.Count; i++)
                            Console.WriteLine(manager.Students[i].PrintDetails());
                        break;

                    case "6":
                        for (int i = 0; i < manager.Courses.Count; i++)
                            Console.WriteLine(manager.Courses[i].PrintDetails());
                        break;

                    case "7":
                        for (int i = 0; i < manager.Instructors.Count; i++)
                            Console.WriteLine(manager.Instructors[i].PrintDetails());
                        break;

                    case "8":
                        Console.Write("Enter Student ID: ");
                        int searchSId = Convert.ToInt32(Console.ReadLine());
                        Student foundStudent = manager.FindStudent(searchSId);

                       
                        if (foundStudent != null)
                        {
                            Console.WriteLine(foundStudent.PrintDetails());
                        }
                        else
                        {
                            Console.WriteLine("Student not found!");
                        }
                        break;

                    case "9":
                        Console.Write("Enter Course ID: ");
                        int searchCId = Convert.ToInt32(Console.ReadLine());         
                        Course foundCourse = manager.FindCourse(searchCId);
                        if (foundCourse != null)
                        {
                            Console.WriteLine(foundCourse.PrintDetails());
                        }
                        else
                        {
                            Console.WriteLine("Course not found!");
                        }
                        break;

                    case "10":
                        running = false;
                        Console.WriteLine("Goodbye!");
                        break;

                    case "11":
                        Console.Write("Enter Student ID: ");
                        int sIdBon = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter Course ID: ");
                        int cIdBon = Convert.ToInt32(Console.ReadLine());

                        
                        bool isEnrolled = manager.IsStudentEnrolled(sIdBon, cIdBon);

                        if (isEnrolled)
                        {
                            Console.WriteLine("Yes, the student is enrolled in this course");
                        }
                        else
                        {
                            Console.WriteLine("No, the student is not enrolled");
                        }
                        break;

                    case "12":
                        Console.Write("Enter Course Name: ");
                        string cName = Console.ReadLine();

                       
                        string instructorName = manager.GetInstructorNameByCourseName(cName);
                        Console.WriteLine("Instructor Name: " + instructorName);
                        break;

                    default:
                        Console.WriteLine("Invalid");
                        break;
                }

           }
         
        }
            }
}
        
   

