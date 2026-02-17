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
    public class UsersRepository : IUsersRepository
    {
        private readonly TestingProgramDb _context = new TestingProgramDb();

        public User ValidateUser(string login, string passw)
        {
            User user = _context.Users.Where(x => x.Login == login && x.Password == passw).FirstOrDefault();

            if (user == null)
                return null;

            return user;
        }

        public bool IsAdmin(string login, string passw)
        {
            User user = _context.Users.Where(x => x.Login == login && x.Password == passw).FirstOrDefault();

            if (user != null && user.RoleId == 2)
                return true;

            return false;
        }

        public bool IsUser(string login, string passw)
        {
            User user = _context.Users.Where(x => x.Login == login && x.Password == passw).FirstOrDefault();

            if (user != null && user.RoleId == 3)
                return true;

            return false;
        }


        public void AddUser(User newUser)
        {
            _context.Users.Add(newUser);
            _context.SaveChangesAsync();
        }

        public void UpdateUser(User changedUser)
        {
            var user = _context.Users.Find(changedUser.Id);
            if (user != null)
            {
                _context.Users.AddOrUpdate(changedUser);
                _context.SaveChanges();
            }
        }

        public void DeleteUser(int userId)
        {
            var user = _context.Users.Find(userId);
            if (user != null)
                _context.Users.Remove(user);
            _context.SaveChanges();
        }

        public List<User> GetAllUsers()
        {
            return _context.Users.Where(user => user.RoleId == 3).ToList();
        }

        public User FindUserByName(string userName)
        {
            return _context.Users.Where(user => user.Name == userName).FirstOrDefault();
        }
    }
}
