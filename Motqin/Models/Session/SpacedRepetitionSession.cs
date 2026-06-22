using Motqin.Enums;
using Motqin.Models.Session;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Motqin.Models.Session
{
    public class SpacedRepetitionSession : StudySession
    {
        [Required]
        public string QuestionsCategory { get; set; }

        public int RepetitionNumber { get; set; } = 0;

        public StudySessionStatuses StudySessionStatuses { get; set; }

        public int Score { get; set; }

        public virtual ICollection<QuestionDetails> QuestionDetails { get; set; } = new List<QuestionDetails>();
    }
}
