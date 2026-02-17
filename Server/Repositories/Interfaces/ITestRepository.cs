using ModelsLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Repositories.Interfaces
{
    public interface ITestRepository
    {
        void AddTest(Test newTest);
        void DelTest(int testId);
        void UpdateTest(Test changedTest);
        List<Test> GetAllTests();
        Test GetTestsById(int testId);
        List<Test> GetAllAvailableTests();
    }
}
