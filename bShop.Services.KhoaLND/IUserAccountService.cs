using bShop.Entities.KhoaLND.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bShop.Services.KhoaLND
{
    public interface IUserAccountService
    {
        Task<UserAccount> LoginAsync(string email, string password);
    }
}
