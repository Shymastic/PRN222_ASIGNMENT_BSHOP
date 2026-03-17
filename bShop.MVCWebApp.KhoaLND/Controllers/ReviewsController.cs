using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using bShop.Entities.KhoaLND.Models;
using bShop.Repositories.KhoaLND.DBContext;
using bShop.Services.KhoaLND;
using Microsoft.AspNetCore.Authorization;

namespace bShop.MVCWebApp.KhoaLND.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly IReviewService _reviewSerivce;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewSerivce = reviewService;
        }
        [Authorize(Roles ="1,2,3")]
        // GET: Reviews
        public async Task<IActionResult> Index(int? rating, string productName, string buyerName, int page)
        {
            var search = await _reviewSerivce.SearchReviewsAsync(
    rating,
    productName,
    buyerName
);

            ViewData["Rating"] = rating;
            ViewData["ProductName"] = productName;
            ViewData["BuyerName"] = buyerName;
            int pageSize = 10;
            int totalReviews = search.Count();
            var reviews = search
                .Skip((page - 1) * 10)
                .Take(10)
                .ToList();
            ViewData["CurrentPage"] = page;
            ViewData["TotalPages"] = (int)Math.Ceiling(totalReviews / (double)pageSize);
            return View(reviews);
        }
        [Authorize(Roles = "1,2,3")]
        // GET: Reviews/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var review = await _reviewSerivce.GetReviewByIdAsync(id.Value);

            if (review == null)
                return NotFound();

            return View(review);
        }

        [Authorize(Roles = "1,2")]
        // GET: Reviews/Create
        public async Task<IActionResult> Create()
        {
            ViewData["BuyerId"] = new SelectList(
                await _reviewSerivce.GetBuyerSelectListAsync(),
                "Id",
                "Name"
            );

            ViewData["ProductId"] = new SelectList(
                await _reviewSerivce.GetProductSelectListAsync(),
                "Id",
                "Name"
            );

            ViewData["OrderDetailId"] = new SelectList(
                await _reviewSerivce.GetOrderDetailSelectListAsync(),
                "Id",
                "Name"
            );

            return View();
        }
        // POST: Reviews/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = "1,2")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ReviewId,ProductId,BuyerId,OrderDetailId,Rating,Comment")] Review review)
        {
            if (!ModelState.IsValid)
            {
                ViewData["BuyerId"] = new SelectList(
    await _reviewSerivce.GetBuyerSelectListAsync(),
    "Id",
    "Name"
);

                ViewData["ProductId"] = new SelectList(
                    await _reviewSerivce.GetProductSelectListAsync(),
                    "Id",
                    "Name"
                );

                ViewData["OrderDetailId"] = new SelectList(
                    await _reviewSerivce.GetOrderDetailSelectListAsync(),
                    "Id",
                    "Name"
                );
                return View(review);
            }

            try
            {
                await _reviewSerivce.CreateReviewAsync(review);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewData["BuyerId"] = new SelectList(
     await _reviewSerivce.GetBuyerSelectListAsync(),
    "Id",
    "Name"
);

                ViewData["ProductId"] = new SelectList(
                    await _reviewSerivce.GetProductSelectListAsync(),
                    "Id",
                    "Name"
                );

                ViewData["OrderDetailId"] = new SelectList(
                    await _reviewSerivce.GetOrderDetailSelectListAsync(),
                    "Id",
                    "Name"
                );
                return View(review);
            }
        }
        [Authorize(Roles = "1")]
        // GET: Reviews/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var review = await _reviewSerivce.GetReviewByIdAsync(id.Value);
            if (review == null)
            {
                return NotFound();
            }
            ViewData["BuyerId"] = new SelectList(
                await _reviewSerivce.GetBuyerSelectListAsync(),
                "Id",
                "Name"
            );

            ViewData["ProductId"] = new SelectList(
                await _reviewSerivce.GetProductSelectListAsync(),
                "Id",
                "Name"
            );

            ViewData["OrderDetailId"] = new SelectList(
                await _reviewSerivce.GetOrderDetailSelectListAsync(),
                "Id",
                "Name"
            );
            return View(review);
        }

        // POST: Reviews/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = "1")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ReviewId,Rating,Comment")] Review review)
        {
            if (id != review.ReviewId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _reviewSerivce.UpdateReviewAsync(review);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await ReviewExistsAsync(review.ReviewId))
                    {
                        return NotFound();
                    }

                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["BuyerId"] = new SelectList(
                await _reviewSerivce.GetBuyerSelectListAsync(),
                "Id",
                "Name"
            );

            ViewData["ProductId"] = new SelectList(
                await _reviewSerivce.GetProductSelectListAsync(),
                "Id",
                "Name"
            );

            ViewData["OrderDetailId"] = new SelectList(
                await _reviewSerivce.GetOrderDetailSelectListAsync(),
                "Id",
                "Name"
            );
            return View(review);
        }
        [Authorize(Roles = "1")]
        // GET: Reviews/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var review = await _reviewSerivce.GetReviewByIdAsync(id.Value);
            if (review == null)
            {
                return NotFound();
            }

            return View(review);
        }
        [Authorize(Roles = "1")]
        // POST: Reviews/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var review = await _reviewSerivce.GetReviewByIdAsync(id);
            if (review != null)

            {
                await _reviewSerivce.RemoveReview(review);
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> ReviewExistsAsync(int id)
        {
            return await _reviewSerivce.GetReviewByIdAsync(id) != null;
        }
    }
}
