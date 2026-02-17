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
    public class QuestionRepository : IQuestionRepository
    {
        private readonly TestingProgramDb _context = new TestingProgramDb();

        public void AddQuestion(Question newQuestion)
        {
            _context.Questions.Add(newQuestion);
            _context.SaveChangesAsync();
        }

        public void DelQuestion(int questionId)
        {
            var question = _context.Questions.Find(questionId);
            if (question != null)
                _context.Questions.Remove(question);
            _context.SaveChanges();
        }

        public void UpdateQuestion(Question changedQuestion)
        {
            var question = _context.Questions.Find(changedQuestion.Id);
            if (question != null)
            {
                _context.Questions.AddOrUpdate(changedQuestion);
                _context.SaveChanges();
            }
        }

        public List<Question> GetAllQuestions()
        {
            return _context.Questions.ToList();
        }

        public List<Question> GetQuestionsByTestId(int testId)
        {
            return _context.Questions.Where(q => q.TestId == testId).ToList();
        }

        public Question GetQuestionById(int questionId)
        {
            return _context.Questions.FirstOrDefault(q => q.Id == questionId);
        }
    }
}
