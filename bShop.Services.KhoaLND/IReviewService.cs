using bShop.Entities.KhoaLND.Models;
using bShop.Repositories.KhoaLND;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bShop.Services.KhoaLND
{
    public interface IReviewService
    {
        Task<List<Review>> GetAllReviewsAsync();
        Task<Review> GetReviewByIdAsync(int reviewId);
        Task<List<Review>> SearchReviewsAsync(int? rating, string productName, string buyerName);
        Task<int> UpdateReviewAsync(Review review);
        Task<int> CreateReviewAsync(Review review);
        Task<bool> RemoveReview(Review review);
        Task<List<SelectItemDto>> GetBuyerSelectListAsync();
        Task<List<SelectItemDto>> GetProductSelectListAsync();
        Task<List<SelectItemDto>> GetOrderDetailSelectListAsync();
    }
}
