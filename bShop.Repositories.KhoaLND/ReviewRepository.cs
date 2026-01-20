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
    public class ReviewRepository : GenericRepository<Review>
    {
        public async Task<Review> GetReviewsByIdAsync(int reviewId)
        {
            return await _context.Reviews.Include(r => r.Buyer).Include(r => r.OrderDetail).Include(r => r.Product).FirstOrDefaultAsync(r => r.ReviewId == reviewId);
        }
        public async Task<List<Review>> GetALlReviews()
        {
            return await _context.Reviews.Include(r=>r.Buyer).Include(r=>r.OrderDetail).Include(r=>r.Product).ToListAsync();
        }
        public async Task<List<Review>> SearchAsync(int? rating, string productName, string buyerName)
        {
            return await _context.Reviews.Include(r => r.Buyer).Include(r => r.Product).Include(r=>r.OrderDetail)
                .Where(r => (r.Rating == rating || !rating.HasValue)
                && (r.Product.ProductName.Contains(productName) || productName == null || productName.Length == 0)
                && (r.Buyer.UserAccount.UserName.Contains(buyerName) || buyerName == null || buyerName.Length == 0))
                .ToListAsync();
        }

        public async Task<Review?> GetByOrderDetailIdAsync(int? orderDetailId)
        {
             return await _context.Reviews.FirstOrDefaultAsync(r => r.OrderDetailId == orderDetailId);
        }
    }


}
