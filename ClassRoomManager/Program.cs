namespace ClassRoomManager
{

    internal class Program
    {
        static void Main(string[] args)
        {
            //List of tools that should be taught during the utbildnign
            Tool[] toolCatalog = new Tool[]
            {
                new Tool { Name = "C#", Description = "Basic programing", Difficulty = 5},
                new Tool { Name = "Git", Description = "Source control", Difficulty = 5},
                new Tool { Name = "SQL", Description = "Relation database", Difficulty = 5},
                new Tool { Name = "Debugging", Description = "Solve problems", Difficulty=5},
                new Tool { Name = "Javascript", Description = "Poop", Difficulty = 5}
            };

            //List of students, was empty, now contains mockdata
            List<Student> students = new List<Student>
            {
                new Student { Name = "Alina", IsPresent = false, ProgramingLevel = 0, Tools = new List<Tool>() },
                new Student { Name = "Artin", IsPresent = false, ProgramingLevel = 0, Tools = new List<Tool>() },
                new Student { Name = "Sebastian", IsPresent = false, ProgramingLevel = 0, Tools= new List<Tool>() },
                new Student { Name = "Avdja", IsPresent = false, ProgramingLevel = 0, Tools = new List<Tool>() },
                new Student { Name = "Linda", IsPresent = false, ProgramingLevel = 0, Tools = new List<Tool>() }
            };

            List<Student> dotnetCloud25 = new List<Student>
            {
                new Student {Name = "Josef", IsPresent = false, ProgramingLevel = 0, Tools = new List<Tool>()},
                new Student {Name = "Million", IsPresent = false, ProgramingLevel = 0, Tools = new List<Tool>()}
            };

            List<Student> java25 = new List<Student>
            {
                new Student {Name = "Kalle kanyl", IsPresent = false, ProgramingLevel = 0, Tools = new List<Tool>()},
                new Student {Name = "Ahmed påkörd", IsPresent = false, ProgramingLevel = 0, Tools = new List<Tool>()},
            };

            bool running = true;
            while (running)
            {
                Console.Clear();

                Console.WriteLine("=== KLASSRUMSIMULATORN potaits===");
                Console.WriteLine("[1] Add student");
                Console.WriteLine("[2] Take attendence");
                Console.WriteLine("[3] Run lecture (Choose tool)");
                Console.WriteLine("[4] Show Student list");
                Console.WriteLine("[5] Show individual Student details");
                Console.WriteLine("[6] Reset attendence list");
                Console.WriteLine("[7] Exit program");
                Console.Write("Option: ");
                int choice = int.Parse(Console.ReadLine());

                switch(choice)
                {
                    case 1:
                        ClassRoomHelper.AddStudent(students);
                        break;
                    case 2:
                        ClassRoomHelper.MarkAttendance(students);
                        break;
                    case 3:
                        ClassRoomHelper.RunLesson(students, toolCatalog);
                        break;
                    case 4:
                        ClassRoomHelper.PrintRoster(students);
                        break;
                    case 5:
                        ClassRoomHelper.ShowStudentDetails(java25);
                        break;
                    case 6:
                        ClassRoomHelper.ResetAttendance(students);
                        break;
                    case 7:
                        Console.WriteLine("Exit");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option");
                        break;
                }

            }

        }
    }
}
