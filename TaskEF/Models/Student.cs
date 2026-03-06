using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace TaskEF.Models
{
    internal class Student
    {
        public int StudentId { get; set; }

       [Column(TypeName = "nvarChar(100)")]
        public string Name { get; set; } = string.Empty;    
       [Column(TypeName = "varChar(10)")]
        public string? PhoneNumber { get; set; }

        public DateTime RegisteredOn { get; set; }  

        public DateTime? Birthday { get; set; }

        public List<StudentCourse> StudentCourses { get; set; } = [];
        public List<Homework> Homeworks { get; set; } = [];
    }
}
