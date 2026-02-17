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
    public class PassedAnswerRepository : IPassedAnswerRepository
    {
        private readonly TestingProgramDb _context = new TestingProgramDb();

        public void AddPassedAnswers(List<PassedAnswer> newPassedAnswers)
        {
            foreach (PassedAnswer passedAnswer in newPassedAnswers)
            {
                _context.PassedAnswers.Add(passedAnswer);
            }
            _context.SaveChangesAsync();
        }

        public List<PassedAnswer> GetAllPassedAnswers()
        {
            return _context.PassedAnswers.ToList();
        }
    }
}
