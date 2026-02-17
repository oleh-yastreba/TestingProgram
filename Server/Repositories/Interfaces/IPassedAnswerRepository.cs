using ModelsLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Repositories.Interfaces
{
    public interface IPassedAnswerRepository
    {
        void AddPassedAnswers(List<PassedAnswer> newPassedAnswers);
        List<PassedAnswer> GetAllPassedAnswers();
    }
}
