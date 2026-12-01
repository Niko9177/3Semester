using JustTickIt.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace JustTickIt.DataAccess.DatabaseAccess
{
    public interface IAdminstratorAccess
    {
        IEnumerable<Adminstrator>? GetAdminstratorAll();
        Adminstrator? GetAdminstratorById(int targetId);

        // NotImplemented
        Adminstrator? GetAdminstratorByUsername(string targetUsername);
        int CreateAdminstrator(Adminstrator adminstratorToAdd);
        bool UpdateAdminstrator(Adminstrator adminstratorToUpdate);
        bool DeleteAdminstratorById(int id);
    }
}
