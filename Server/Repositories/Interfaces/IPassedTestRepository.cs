using ModelsLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Repositories.Interfaces
{
    public interface IPassedTestRepository
    {
        void AddPassedTest(PassedTest newPassedTest);
        List<PassedTest> GetAllPassedTests();
    }
}
