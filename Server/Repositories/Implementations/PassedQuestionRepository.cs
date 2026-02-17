using ModelsLibrary.Models;
using Server.EF;
using Server.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Repositories.Implementations
{
    public class PassedQuestionRepository : IPassedQuestionRepository
    {
        private readonly TestingProgramDb _context = new TestingProgramDb();

        public void AddPassedQuestions(List<PassedQuestion> newPassedQuestions)
        {
            foreach (PassedQuestion passedQuestion in newPassedQuestions)
            {
                _context.PassedQuestions.Add(passedQuestion);
            }
            _context.SaveChangesAsync();
        }

        public List<PassedQuestion> GetAllPassedQuestions()
        {
            return _context.PassedQuestions.ToList();
        }
    }
}
