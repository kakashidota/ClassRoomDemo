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

            //List of students, empty for now
            List<Student> students = new List<Student>();

            bool running = true;
            while (running)
            {
                Console.Clear();

                Console.WriteLine("=== KLASSRUMSIMULATORN ===");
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
                        Console.WriteLine("SHow individual student");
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
