using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleProject
{
    internal class Student
    {
        public  Guid Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public Student(int id, string name, string surname)
        {
            Id =Guid.NewGuid();
            Name = name;
            Surname = surname;
        }
        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Surname: {Surname}";
        }
    }
}
