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
    [Table("Tests")]
    public class Test
    {
        public int Id { get; set; }

        [Required]
        [StringLength(300)]
        public string Title { get; set; }

        [Required]
        public int AllowedAttemptions { get; set; }

        public bool IsActive { get; set; }


        public virtual List<Question> Questions { get; set; }
        public virtual List<PassedTest> PassedTests { get; set; }
    }
}
