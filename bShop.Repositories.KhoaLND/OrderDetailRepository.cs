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
    public class OrderDetailRepository : GenericRepository<OrderDetail>
    {
        public async Task<List<SelectItemDto>> GetOrderDetailSelectListAsync()
        {
            return await _context.OrderDetails.Include(o => o.Order)
                .Select(o => new SelectItemDto
                {
                    Id = o.OrderDetailId,
                    Name = $"Order #{o.OrderId}"
                })
                .ToListAsync();
        }
        public async Task<OrderDetail?> GetByIdAsync(int id)
        {
            return await _context.OrderDetails
                .Include(o => o.Order)
                .FirstOrDefaultAsync(o => o.OrderDetailId == id);
        }
    }
}
