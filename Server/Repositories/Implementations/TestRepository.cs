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
    public class TestRepository : ITestRepository
    {
        private readonly TestingProgramDb _context = new TestingProgramDb();

        public void AddTest(Test newTest)
        {
            _context.Tests.Add(newTest);
            _context.SaveChangesAsync();
        }

        public void DelTest(int testId)
        {
            var test = _context.Tests.Find(testId);
            if (test != null)
                _context.Tests.Remove(test);
            _context.SaveChanges();
        }

        public void UpdateTest(Test changedTest)
        {
            var test = _context.Tests.Find(changedTest.Id);
            if (test != null)
            {
                _context.Tests.AddOrUpdate(changedTest);
                _context.SaveChanges();
            }
        }

        public List<Test> GetAllTests()
        {
            return _context.Tests.ToList();
        }

        public Test GetTestsById(int testId)
        {
            return _context.Tests.FirstOrDefault(t => t.Id == testId);
        }

        public List<Test> GetAllAvailableTests()
        {
            return _context.Tests.Where(t => t.IsActive == true).ToList();
        }
    }
}