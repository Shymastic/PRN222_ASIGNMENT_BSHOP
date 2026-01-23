using bShop.Entities.KhoaLND.Models;
using bShop.Repositories.KhoaLND.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bShop.Repositories.KhoaLND
{
    public class UserAccountRepository : GenericRepository<UserAccount>
    {
        public async Task<UserAccount> Login(string email, string password)
        {
            return await Task.Run(() => _context.UserAccounts
                .FirstOrDefault(ua => ua.Email == email && ua.Password == password && ua.IsActive == true));
        }

    }
}
