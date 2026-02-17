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
    public class PassedTestRepository : IPassedTestRepository
    {
        private readonly TestingProgramDb _context = new TestingProgramDb();

        public void AddPassedTest(PassedTest newPassedTest)
        {
            _context.PassedTests.Add(newPassedTest);
            _context.SaveChangesAsync();
        }

        public List<PassedTest> GetAllPassedTests()
        {
            return _context.PassedTests.ToList();
        }
    }
}
