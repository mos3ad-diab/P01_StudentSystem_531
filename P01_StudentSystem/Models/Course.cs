using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace P01_StudentSystem.Models
{
    internal class Course
    {
        public int CourseId { get; set; }
        [MaxLength(80)]
        [Unicode(true)]
        public string? Name { get; set; }
        [Unicode(true)]
        public string? Description { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Price { get; set; }

        public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
        public ICollection<HomeWork> HomeWorks { get; set; } = new List<HomeWork>();
        public ICollection<Resource> Resources { get; set; } = new List<Resource>();

    }
}
