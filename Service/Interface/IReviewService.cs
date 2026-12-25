namespace Service.Interface;

using Domain.DTOs.Reviews;

public interface IReviewService
{
    Task<ReviewResponseDto> CreateReviewAsync(
        Guid reviewerId,
        ReviewRequestDto request);

    Task<IEnumerable<ReviewResponseDto>> GetReviewsForUserAsync(
        Guid reviewedUserId);

    Task<double> GetAverageRatingAsync(Guid reviewedUserId);

    Task<bool> DeleteReviewAsync(Guid reviewId, Guid reviewerId);
    
    Task<ReviewResponseDto?> GetReviewByIdAsync(Guid reviewId);
}
