using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Scaffolding.Models;

public partial class StudentCourse
{
    [Key]
    [Column("StudentCourseID")]
    public int StudentCourseId { get; set; }

    [Column("StudentID")]
    public int? StudentId { get; set; }

    [Column("CourseID")]
    public int? CourseId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EnrollmentDate { get; set; }

    [ForeignKey("CourseId")]
    [InverseProperty("StudentCourses")]
    public virtual Course? Course { get; set; }

    [ForeignKey("StudentId")]
    [InverseProperty("StudentCourses")]
    public virtual Student? Student { get; set; }
}
