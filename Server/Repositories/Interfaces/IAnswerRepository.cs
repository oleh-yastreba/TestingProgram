using ModelsLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Repositories.Interfaces
{
    public interface IAnswerRepository
    {
        void AddAnswer(Answer newAnswer);
        void DelAnswer(int answerId);
        void UpdateAnswer(Answer changedAnswer);
        List<Answer> GetAllAnswers();
        List<Answer> GetAllAnswersByQuestionId(int questionId);
        Answer GetAnswersById(int answerId);
    }
}
