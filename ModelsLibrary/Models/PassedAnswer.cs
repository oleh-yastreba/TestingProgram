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
    [Table("PassedAnswers")]
    public class PassedAnswer
    {
        public int Id { get; set; }

        [Required]
        public int AnswerId { get; set; }

        [Required]
        public bool IsCorrect { get; set; }


        public virtual Answer Answer { get; set; }
    }
}
