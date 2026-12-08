

﻿using DonationHub.Application.Common.Dtos;
using DonationHub.Application.Features.Campaigns.Common;
using DonationHub.Domain.Results;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.Queries.GetMyCampaigns
{
    public record GetMyCampaignsQuery(
        int Page = 1,
        int PageSize = 20,
        string? Search = null,
        Guid? CategoryId = null,
        string? Status = null,
        string? SortBy = null,
        bool Descending = true) : IRequest<Result<PagedList<MainInfoCampginDto>>>;
}
