using bShop.Entities.KhoaLND.Models;
using bShop.Repositories.KhoaLND.Basic;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bShop.Repositories.KhoaLND
{
    public class BuyerRepository : GenericRepository<Buyer>
    {
        public async Task<List<SelectItemDto>> GetBuyerSelectListAsync()
        {
            return await _context.Buyers
                .Select(b => new SelectItemDto
                {
                    Id = b.BuyerId,
                    Name = b.UserAccount.UserName 
                })
                .ToListAsync();
        }
    }
    public class SelectItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
