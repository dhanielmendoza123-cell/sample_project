using System.ComponentModel.DataAnnotations;

namespace BulkyWeb.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        public String Name { get; set; }
    }
}
