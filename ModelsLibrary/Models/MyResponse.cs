using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelsLibrary.Models
{
    [Serializable]
    public class MyResponse
    {
        public string Message { get; set; }
        public string UserRole { get; set; }
        public User CurrentUser { get; set; }
        public List<User> Users { get; set; }
        public List<Test> Tests { get; set; }
        public List<Question> Questions { get; set; }
        public List<Answer> Answers { get; set; }
        public List<PassedTest> PassedTests { get; set; }
        public List<PassedQuestion> PassedQuestions { get; set; }
        public List<PassedAnswer> PassedAnswers { get; set; }
    }
}
