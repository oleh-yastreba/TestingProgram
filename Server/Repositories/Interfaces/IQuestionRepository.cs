using ModelsLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Repositories.Interfaces
{
    public interface IQuestionRepository
    {
        void AddQuestion(Question newQuestion);
        void DelQuestion(int questionId);
        void UpdateQuestion(Question changedQuestion);
        List<Question> GetAllQuestions();
        List<Question> GetQuestionsByTestId(int testId);
        Question GetQuestionById(int questionId);
    }
}
