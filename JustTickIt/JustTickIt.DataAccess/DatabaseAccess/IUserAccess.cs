using JustTickIt.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace JustTickIt.DataAccess.DatabaseAccess
{
    public interface IUserAccess
    {
        IEnumerable<User>? GetUserAll();
        User? GetUserById(int targetId);
        User? GetUserByUsername(string targetUsername);
        bool UpdateUser(User userToUpdate);

        // NotImplemented
        int CreateUser(User userToAdd);
        bool DeleteUserById(int id);
    }
}
