    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleProject
{
    public enum ClassroomType
    {
        Backend=1,
        Frontend
    }
    internal class Classroom
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public ClassroomType Type { get; set; }
        public List<Student> Students { get; set; }

        public Classroom(string name, ClassroomType type )
        {
            Id = Guid.NewGuid();
            Name = name;
            Type= type;
            Students = new List<Student>();
        }
        public void AddStudent(Student student)
        {
            int limit=Type==ClassroomType.Backend ? 20 : 15;
            if (Students.Count >= limit)
            {
                Console.WriteLine($"Sinif artiq doludur.Usaq sayi-{Students.Count}");
            return;
            }
            Students.Add(student);
            Console.WriteLine($"{student.Id}-{student.Name},{student.Surname} elave edildi");
        }
        public Student FindStudentById(Guid id)
        {
            return Students.FirstOrDefault(s => s.Id == id);
        }

        public void DeleteStudent(Guid id)
        {
            var student=FindStudentById(id);
            if (student==null)
            {
                throw new StudentNotFoundException("telebe tapilmadi");
            }
            Students.Remove(student);
            Console.WriteLine($"{student.Id}-{student.Name},{student.Surname} silindi");
        }
        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Type: {Type}, Student Count: {Students.Count}";
        }
    }
}
