using DonationHub.API.Dtos.Categories;
using DonationHub.Application.Features.Categories.Commands.CreateCategory;
using DonationHub.Application.Features.Categories.Commands.DeleteCategory;
using DonationHub.Application.Features.Categories.Queries.GetCategories;
using DonationHub.Application.Features.Categories.Queries.GetCategoryById;
using DonationHub.Application.Features.Categories.Commands.UpdateCategory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Asp.Versioning;
using DonationHub.Shared.Localization;
using Microsoft.Extensions.Localization;

namespace DonationHub.API.Controllers
{
    [ApiController]
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/categories")]
    public class CategoryController(
        ISender _mediator,
        IStringLocalizer<SharedResources> localizer, ILogger<CategoryController> _logger) : APIBaseController(localizer)
    {

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateCategoryRequest request,
            CancellationToken ct)
        {
            var command = new CreateCategoryCommand(request.NameAr,
                request.NameEn,
                request.DescriptionAr,
                request.DescriptionEn);

            var result = await _mediator.Send(command, ct);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error!);


            return Created($"/api/v1/categories/{result.Value!.Id}", result.Value);
        }
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(UpdateCategoryRequest request,
                                                Guid id,
                                                CancellationToken ct)
        {
            var command = new UpdateCategoryCommand(id, request.NameAr,
                request.NameEn,
                request.DescriptionAr,
                request.DescriptionEn);

            var result = await _mediator.Send(command, ct);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error!);

            return Ok(result.Value);


        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var command = new DeleteCategoryCommand(id);

            var result = await _mediator.Send(command, ct);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error!);

            return NoContent();
        }


        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id, CancellationToken ct)
        {
            var query = new GetCategoryByIdQuery(id, base.IsAdminOrCampaignManager);

            var result = await _mediator.Send(query, ct);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error!);

            var category = result.Value!;
            return Ok(result.Value);
        }


        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken ct)
        {
            _logger.LogInformation("New request recieved");
            var query = new GetCategoriesQuery(base.IsAdminOrCampaignManager);

            var result = await _mediator.Send(query, ct);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error!);

            return Ok(result.Value!);
        }
    }
}

           