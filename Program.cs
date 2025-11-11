using System.Xml.Serialization;

namespace ConsoleProject
{
    internal class Program
    {
        static List<Classroom> classrooms = new List<Classroom>();
        static void Main(string[] args)
        {
        restart:
            Console.WriteLine("Menu");
            Console.WriteLine("1-Classroom yarat");
            Console.WriteLine("2-Student yarat");
            Console.WriteLine("3-Butun telebeleri ekrana cixart");
            Console.WriteLine("4-Secilmis sinifdeki telebeleri ekrana cixart");
            Console.WriteLine("4-Telebeni sil");
            Console.Write("Seciminizi edin: ");
            string choice = Console.ReadLine();
            try
            {
                switch (choice)
                {
                    case "1":
                        CreateClassroom();
                        break;
                    case "2":
                        CreateStudent();
                        break;
                    case "3":
                        ShowAllStudents();
                        break;
                    case "4":
                        //----------
                        break;
                    case "5":
                        DeleteStudent();
                        break;
                    default:
                        Console.WriteLine("Duzgun secim edin");
                        break;
                }

            }
            catch (ClassroomNotFoundException ex)
            {

                Console.WriteLine($"{ex.Message}");
            }
            catch (StudentNotFoundException ex)
            {
                Console.WriteLine($"{ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xeta bas verdi: {ex.Message}");
            }
            goto restart;

        }
        //static void CreateClassroom()

        //Console.Write("Sinif adini daxil edin: ");
        //string name = Console.ReadLine();
        //Console.Write("Sinif tipini daxil edin (1-Backend, 2-Frontend): ");
        //int typeInput = int.Parse(Console.ReadLine());
        //ClassroomType type = (ClassroomType)typeInput;
        //Classroom classroom = new Classroom(name, type);
        //Console.WriteLine($"Sinif yaradildi: {classroom}");
        static void CreateClassroom()
        {
            string name = Helper.ClassroomError("Sinif adini daxil edin: ");
            Console.Write("Sinif tipi (1 - Backend, 2 - Frontend): ");
            string typeChoice = Console.ReadLine();
            ClassroomType type = typeChoice == "1" ? ClassroomType.Backend : ClassroomType.Frontend;

            Classroom classroom = new Classroom(name, type);
            classrooms.Add(classroom);
            Console.WriteLine($"{classroom.Name} adli sinif yaradildi");
        }

        //static void CreateStudent()
        //{
        //    Console.Write("Telebenin adini daxil edin: ");
        //    string name = Console.ReadLine();
        //    Console.Write("Telebenin soyadini daxil edin: ");
        //    string surname = Console.ReadLine();
        //    Student student = new Student(0, name, surname);
        //    Console.WriteLine($"Telebe yaradildi: {student}");
        static void CreateStudent()
        {
            if (classrooms.Count == 0)
            {
                Console.WriteLine("Ilk olaraq sinif yaradilmali");
                return;
            }
            Console.WriteLine("Movcud sinifler:");
            for (int i = 0; i < classrooms.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {classrooms[i].Name} ({classrooms[i].Type})");
            }
            Console.Write("Telebe elave etmek istediyiniz sinifi secin: ");
            int classroomChoice = int.Parse(Console.ReadLine());
            if (classroomChoice < 1 || classroomChoice > classrooms.Count)
            {
                Console.WriteLine("Duzgun sinif secimi edin");
                return;
            }
            Classroom selectedClassroom = classrooms[classroomChoice - 1];
            string name = Helper.NameError("Telebenin adini daxil edin: ");
            string surname = Helper.NameError("Telebenin soyadini daxil edin: ");
            Student student = new Student(0, name, surname);
            selectedClassroom.AddStudent(student);
        }
        static void ShowAllStudents()
        {
            if (classrooms.Count == 0)
            {
                Console.WriteLine("Hele sinif yaradilmeyib");
                return;
            }
            foreach (var classroom in classrooms)
            {
                Console.WriteLine($"Sinif: {classroom.Name} ({classroom.Type})");
                if (classroom.Students.Count == 0)
                {
                    Console.WriteLine("  Hele telebe yoxdur");
                    continue;
                }
                foreach (var student in classroom.Students)
                {
                    Console.WriteLine($"  {student.Id} - {student.Name} {student.Surname}");
                }
            }
        }
        static void DeleteStudent()
        {
            if (classrooms.Count == 0)
            {
                Console.WriteLine("Hele sinif yaradilmeyib");
                return;
            }
            Console.WriteLine("Movcud sinifler:");
            for (int i = 0; i < classrooms.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {classrooms[i].Name} ({classrooms[i].Type})");
            }
            Console.Write("Telebe silmek istediyiniz sinifi secin: ");
            int classroomChoice = int.Parse(Console.ReadLine());
            if (classroomChoice < 1 || classroomChoice > classrooms.Count)
            {
                Console.WriteLine("Duzgun sinif secimi edin");
                return;
            }
            Classroom selectedClassroom = classrooms[classroomChoice - 1];
            Console.Write("Silmek istediyiniz telebenin ID-sini daxil edin: ");
            Guid studentId = Guid.Parse(Console.ReadLine());
            selectedClassroom.DeleteStudent(studentId);
        }
    }
}
