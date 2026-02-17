using ModelsLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Repositories.Interfaces
{
    public interface IUsersRepository
    {
        User ValidateUser(string login, string passw);
        bool IsAdmin(string login, string passw);
        bool IsUser(string login, string passw);
        void AddUser(User newUser);
        void UpdateUser(User changedUser);
        void DeleteUser(int userId);
        List<User> GetAllUsers();
        User FindUserByName(string userName);
    }
}
