using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Scaffolding.Models;

public partial class StudentAddress
{
    [Key]
    [Column("AddressID")]
    public int AddressId { get; set; }

    [Column("StudentID")]
    public int? StudentId { get; set; }

    [StringLength(100)]
    public string? AddressLine1 { get; set; }

    [StringLength(50)]
    public string? City { get; set; }

    [StringLength(50)]
    public string? State { get; set; }

    [StringLength(10)]
    public string? ZipCode { get; set; }

    [ForeignKey("StudentId")]
    [InverseProperty("StudentAddresses")]
    public virtual Student? Student { get; set; }
}
