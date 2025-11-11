using System.ComponentModel.DataAnnotations.Schema;

namespace ExamManagementAPI.Models
{
    public class Form
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string FieldsJson { get; set; } // JSON string for dynamic fields
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }

        [NotMapped]
        public ICollection<Submission> Submissions { get; set; }
    }
}
