using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace P01_StudentSystem.Models
{
    internal class Student
    {
        public int StudentId { get; set; }
        [MaxLength(100)]
        [Unicode(true)]
        public string? Name { get; set; }
        [MaxLength(10)]
        [Unicode(false)]
        public string? PhoneNumber { get; set; }
        public DateTime RegisteredOn { get; set; }
        public DateTime? Birthday { get; set; }

        public ICollection<StudentCourse> studentCourses { get; set; }
        public ICollection<HomeWork> HomeWorks { get; set; }
    }
}
