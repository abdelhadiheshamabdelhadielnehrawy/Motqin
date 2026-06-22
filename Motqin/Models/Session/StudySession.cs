using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Motqin.Models.Session
{
    public class StudySession
    {
        [Key]
        public int SessionID { get; set; }

        [Required]
        public string UserID { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        [ForeignKey("UserID")]
        public virtual User User { get; set; }

        [Required]
        public int LessonID { get; set; }

        [Required]
        public int SubjectID { get; set; }

        [ForeignKey("LessonID")]
        public virtual Lesson Lesson { get; set; }

        [ForeignKey("SubjectID")]
        public virtual Lesson Subject { get; set; }
    }
}
