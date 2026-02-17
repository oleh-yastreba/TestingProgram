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
    [Table("PassedTests")]
    public class PassedTest
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int TestId { get; set; }

        [Required]
        public int Attemption { get; set; }

        [Required]
        public double MaxScore { get; set; }

        [Required]
        public double PassedScore { get; set; }

        [NotMapped]
        public double PercentageScore { get; set; }


        public virtual User User { get; set; }//
        public virtual Test Test { get; set; }//
    }
}
