using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace abstract_class
{
    using System;

    class Student
    {
        int sid;
        string sname;

        // Constructor
        public Student(int id, string name)
        {
            sid = id;
            sname = name;
        }

        public void Display()
        {
            Console.WriteLine($"ID: {sid}");
            Console.WriteLine($"Name: {sname}");
        }
    }

    class Program
    {
        static void Main()
        {
            Student s = new Student(101, "Praveen");
            s.Display();
        }
    }
}