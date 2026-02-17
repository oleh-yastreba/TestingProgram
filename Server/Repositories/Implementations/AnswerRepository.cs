using ModelsLibrary.Models;
using Server.EF;
using Server.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Repositories.Implementations
{
    public class AnswerRepository : IAnswerRepository
    {
        private readonly TestingProgramDb _context = new TestingProgramDb();

        public void AddAnswer(Answer newAnswer)
        {
            _context.Answers.Add(newAnswer);
            _context.SaveChangesAsync();
        }

        public void DelAnswer(int answerId)
        {
            var answer = _context.Answers.Find(answerId);
            if (answer != null)
                _context.Answers.Remove(answer);
            _context.SaveChanges();
        }

        public void UpdateAnswer(Answer changedAnswer)
        {
            var answer = _context.Answers.Find(changedAnswer.Id);
            if (answer != null)
            {
                _context.Answers.AddOrUpdate(changedAnswer);
                _context.SaveChanges();
            }
        }

        public List<Answer> GetAllAnswers()
        {
            return _context.Answers.ToList();
        }

        public List<Answer> GetAllAnswersByQuestionId(int questionId)
        {
            return _context.Answers.Where(a => a.QuestionId == questionId).ToList();
        }

        public Answer GetAnswersById(int answerId)
        {
            return _context.Answers.FirstOrDefault(a => a.Id == answerId);
        }
    }
}
