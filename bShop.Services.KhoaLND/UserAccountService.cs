using bShop.Entities.KhoaLND.Models;
using bShop.Repositories.KhoaLND;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bShop.Services.KhoaLND
{
    public class UserAccountService : IUserAccountService
    {
        private readonly UserAccountRepository _userAccountRepository;
        public UserAccountService(UserAccountRepository userAccountRepository)
        {
            _userAccountRepository = userAccountRepository;
        }
        public async Task<UserAccount> LoginAsync(string email, string password)
        {
            return await _userAccountRepository.Login(email, password);
        }
    }
}
