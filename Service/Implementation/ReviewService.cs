namespace Service.Implementation;

using Domain.DTOs.Reviews;
using Domain.Entities;
using Repository.Interface;
using Service.Interface;

public class ReviewService : IReviewService
{
    private readonly IRepository<Review> _reviewRepository;
    private readonly IRepository<User> _userRepository;
    private readonly IRepository<Listing> _listingRepository;

    public ReviewService(
        IRepository<Review> reviewRepository,
        IRepository<User> userRepository,
        IRepository<Listing> listingRepository)
    {
        _reviewRepository = reviewRepository;
        _userRepository = userRepository;
        _listingRepository = listingRepository;
    }

    public async Task<ReviewResponseDto> CreateReviewAsync(
        Guid reviewerId,
        ReviewRequestDto request)
    {
        if (reviewerId == request.ReviewedUserId)
        {
            throw new ArgumentException(
                "Users cannot review themselves.");
        }

        if (request.Rating < 1 || request.Rating > 5)
        {
            throw new ArgumentException(
                "Rating must be between 1 and 5.");
        }
        var userId = await _userRepository.Get(
            user => user.Id,
            user => user.Id == request.ReviewedUserId);

        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User does not exist.");
        }

        if (request.ListingId != null)
        {
            var listingId = await _listingRepository.Get(
                listing => listing.Id,
                listing => listing.Id == request.ListingId);

            if (listingId == Guid.Empty)
            {
                throw new ArgumentException("Listing does not exist.");
            }
        }

        var existingReview = await _reviewRepository.Get(
            review => review,
            review => review.ReviewerId == reviewerId &&
                      review.ReviewedUserId == request.ReviewedUserId);

        if (existingReview != null)
        {
            throw new ArgumentException(
                "You have already reviewed this user.");
        }

        var review = new Review
        {
            Id = Guid.NewGuid(),
            ReviewerId = reviewerId,
            ReviewedUserId = request.ReviewedUserId,
            ListingId = request.ListingId,
            Rating = request.Rating,
            Comment = request.Comment,
            CreatedAt = DateTime.UtcNow
        };

        await _reviewRepository.InsertAsync(review);

        return MapToResponseDto(review);
    }

    public async Task<IEnumerable<ReviewResponseDto>> GetReviewsForUserAsync(
        Guid reviewedUserId)
    {
        return await _reviewRepository.GetAllAsync(
            review => new ReviewResponseDto
            {
                Id = review.Id,
                ReviewerId = review.ReviewerId,
                ReviewedUserId = review.ReviewedUserId,
                ListingId = review.ListingId,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            },
            review => review.ReviewedUserId == reviewedUserId,
            orderBy: query => query.OrderByDescending(
                review => review.CreatedAt));
    }
    
    public async Task<ReviewResponseDto?> GetReviewByIdAsync(Guid reviewId)
    {
        var review = await _reviewRepository.Get(
            review => review,
            review => review.Id == reviewId);

        return review == null ? null : MapToResponseDto(review);
    }

    public async Task<double> GetAverageRatingAsync(Guid reviewedUserId)
    {
        var reviews = await _reviewRepository.GetAllAsync(
            review => review.Rating,
            review => review.ReviewedUserId == reviewedUserId);

        var ratings = reviews.ToList();

        if (ratings.Count == 0)
        {
            return 0;
        }

        return ratings.Average();
    }

    public async Task<bool> DeleteReviewAsync(
        Guid reviewId,
        Guid reviewerId)
    {
        var review = await _reviewRepository.Get(
            review => review,
            review => review.Id == reviewId &&
                      review.ReviewerId == reviewerId);

        if (review == null)
        {
            return false;
        }

        await _reviewRepository.DeleteAsync(review);

        return true;
    }

    private static ReviewResponseDto MapToResponseDto(Review review)
    {
        return new ReviewResponseDto
        {
            Id = review.Id,
            ReviewerId = review.ReviewerId,
            ReviewedUserId = review.ReviewedUserId,
            ListingId = review.ListingId,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt
        };
    }
}
