using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskEF.Models
{
    internal class Course
    {
        public int CourseId { get; set; }

        [Column(TypeName ="nvarChar(80)")]
        public string Name { get; set; } = string.Empty;
        [Unicode(true)]
        public string? Description { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public decimal Price { get; set; }

        public List<StudentCourse> StudentCourses { get; set; } = [];
        public List<Homework> Homeworks { get; set; } = [];
        public List<Resource> Resources { get; set; } = []; 
    }
}
