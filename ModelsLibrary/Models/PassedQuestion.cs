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
    [Table("PassedQuestions")]
    public class PassedQuestion
    {
        public int Id { get; set; }

        [Required]
        public int Score { get; set; }

        [Required]
        public int QuestionId { get; set; }


        public virtual Question Question { get; set; }
    }
}
