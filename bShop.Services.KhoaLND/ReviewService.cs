using bShop.Entities.KhoaLND.Models;
using bShop.Repositories.KhoaLND;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace bShop.Services.KhoaLND
{
    public class ReviewService : IReviewService
    {
        private readonly ReviewRepository _reviewRepository;
        private readonly BuyerRepository _buyerRepository;
        private readonly ProductRepository _productRepository;
        private readonly OrderDetailRepository _orderDetailRepository;

        public ReviewService(
            ReviewRepository reviewRepository,
            BuyerRepository buyerRepository,
            ProductRepository productRepository,
            OrderDetailRepository orderDetailRepository)
        {
            _reviewRepository = reviewRepository;
            _buyerRepository = buyerRepository;
            _productRepository = productRepository;
            _orderDetailRepository = orderDetailRepository;
        }

        public async Task<List<Review>> GetAllReviewsAsync()
        {
            return await _reviewRepository.GetALlReviews();
        }

        public async Task<Review> GetReviewByIdAsync(int reviewId)
        {
            var review = await _reviewRepository.GetReviewsByIdAsync(reviewId);
            if (review == null)
                throw new Exception("Review not found");

            return review;
        }

        public async Task<List<Review>> SearchReviewsAsync(int? rating, string productName, string buyerName)
        {
            return await _reviewRepository.SearchAsync(rating, productName, buyerName);
        }

        public async Task<int> CreateReviewAsync(Review review)
        {
            if (review.Rating < 1 || review.Rating > 5)
                throw new Exception("Rating must be between 1 and 5");

            if (await _buyerRepository.GetByIdAsync(review.BuyerId) == null)
                throw new Exception("Buyer does not exist");

            if (await _productRepository.GetByIdAsync(review.ProductId) == null)
                throw new Exception("Product does not exist");

            var orderDetail = await _orderDetailRepository.GetByIdAsync(review.OrderDetailId ?? 0);
            if (orderDetail == null)
                throw new Exception("Order detail does not exist");

            if (orderDetail.Order.BuyerId != review.BuyerId)
                throw new Exception("Buyer does not own this order");

            if (orderDetail.ProductId != review.ProductId)
                throw new Exception("Product does not match order detail");

            if (await _reviewRepository.GetByOrderDetailIdAsync(review.OrderDetailId) != null)
                throw new Exception("This order has already been reviewed");

            review.CreatedAt = DateTime.UtcNow;

            return await _reviewRepository.CreateAsync(review);
        }

        public async Task<int> UpdateReviewAsync(Review review)
        {
            var existingReview = await _reviewRepository.GetReviewsByIdAsync(review.ReviewId);
            if (existingReview == null)
                throw new Exception("Review not found");

            if (review.Rating < 1 || review.Rating > 5)
                throw new Exception("Rating must be between 1 and 5");

            review.BuyerId = existingReview.BuyerId;
            review.ProductId = existingReview.ProductId;
            review.OrderDetailId = existingReview.OrderDetailId;
            review.CreatedAt = existingReview.CreatedAt;

            return await _reviewRepository.UpdateAsync(review);
        }

        public async Task<bool> RemoveReview(Review review)
        {
            var existingReview = await _reviewRepository.GetReviewsByIdAsync(review.ReviewId);
            if (existingReview == null)
                throw new Exception("Review not found");

            return _reviewRepository.Remove(existingReview);
        }

        public async Task<List<SelectItemDto>> GetBuyerSelectListAsync()
        {
            return await _buyerRepository.GetBuyerSelectListAsync();
        }

        public async Task<List<SelectItemDto>> GetProductSelectListAsync()
        {
            return await _productRepository.GetProductSelectListAsync();
        }

        public async Task<List<SelectItemDto>> GetOrderDetailSelectListAsync()
        {
            return await _orderDetailRepository.GetOrderDetailSelectListAsync();
        }
    }
}
