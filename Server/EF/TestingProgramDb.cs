using ModelsLibrary.Models;
using System;
using System.Data.Entity;
using System.Linq;

namespace Server.EF
{
    public class TestingProgramDb : DbContext
    {
        public TestingProgramDb()
            : base("name=TestingProgramDb")
        {
            Configuration.ProxyCreationEnabled = false;
        }

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<Answer> Answers { get; set; }
        public virtual DbSet<Question> Questions { get; set; }
        public virtual DbSet<Test> Tests { get; set; }
        public virtual DbSet<PassedAnswer> PassedAnswers { get; set; }
        public virtual DbSet<PassedQuestion> PassedQuestions { get; set; }
        public virtual DbSet<PassedTest> PassedTests { get; set; }
    }
}