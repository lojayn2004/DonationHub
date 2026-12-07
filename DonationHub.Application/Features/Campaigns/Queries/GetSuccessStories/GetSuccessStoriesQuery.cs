using DonationHub.Application.Features.Campaigns.Common;
using DonationHub.Domain.Results;
using MediatR;


namespace DonationHub.Application.Features.Campaigns.Queries.GetSuccessStories
{
    public record GetSuccessStoriesQuery(
        bool isAdmin,
        int page = 1,
        int pageSize = 20,
        string? search = null,
        Guid? categoryId = null,
        string? sortBy = null,
        bool descending = true) : IRequest<Result<DonationHub.Application.Common.Dtos.PagedList<MainInfoCampginDto>>>
    {
    }
}
