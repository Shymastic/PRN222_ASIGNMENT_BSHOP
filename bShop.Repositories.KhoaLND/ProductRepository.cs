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

    public class ProductRepository : GenericRepository<Product>
    {
        public async Task<List<SelectItemDto>> GetProductSelectListAsync()
        {
            return await _context.Products
                .Select(p => new SelectItemDto
                {
                    Id = p.ProductId,
                    Name = p.ProductName
                })
                .ToListAsync();
        }
    }
}
