using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task8
{
    internal class Student
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        public required string Email { get; set; }

        public DateTime DateOfBirth { get; set; }
    }
}
