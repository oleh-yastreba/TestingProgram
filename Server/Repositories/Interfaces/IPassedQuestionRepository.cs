using ModelsLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Repositories.Interfaces
{
    public interface IPassedQuestionRepository
    {
        void AddPassedQuestions(List<PassedQuestion> newPassedQuestions);
        List<PassedQuestion> GetAllPassedQuestions();
    }
}
