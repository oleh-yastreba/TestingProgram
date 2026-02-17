using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelsLibrary.Models
{
    [Serializable]
    [Table("Questions")]
    public class Question
    {
        public int Id { get; set; }

        [Required]
        [StringLength(1000)]
        public string Title { get; set; }

        public string ImagePath { get; set; }

        [Required]
        public int ScoreWeight { get; set; }

        [Required]
        public int TestId { get; set; }


        public virtual Test Test { get; set; }
        public virtual List<Answer> Answers { get; set; }
        public virtual List<PassedQuestion> PassedQuestions { get; set; }
    }
}
