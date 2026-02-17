using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelsLibrary.Models
{
    [Serializable]
    public class MyRequest
    {
        // User
        public string Header { get; set; }
        public User AuthUser { get; set; }
        // Test
        public Test NewTest { get; set; }
        public Test EditTest { get; set; }
        public int DelTestId { get; set; }
        public int SelectedTestId { get; set; }
        // Question
        public Question NewQuestion { get; set; }
        public Question AddImageQuestion { get; set; }
        public Question DelImageQuestion { get; set; }
        public Question EditQuestion { get; set; }
        public int DelQuestionId { get; set; }
        // Answer
        public Answer NewAnswer { get; set; }
        public Answer EditAnswer { get; set; }
        public int DelAnswerId { get; set; }
        // Passed Test
        public List<PassedAnswer> NewPassedAnswers { get; set; }
        public List<PassedQuestion> NewPasedQuestions { get; set; }
        public PassedTest NewPassedTest { get; set; }

    }
}
