using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using ProductService.Api.Application.CQRS.Category.Mapper;
using ProductService.Api.Application.DTOs.Request;
using ProductService.Api.Application.DTOs.Response;
using ProductService.Api.Application.Exception;

namespace ProductService.Api.Application.CQRS.Category.Commands;

public record UpdateCategoryCommand(
    long Id,
    UpdateCategoryRequest Request) : IRequest<CategoryResponse>;

public class UpdateCategoryCommandHandler(
    IProductDbContext dbContext,
    IDistributedCache cache,
    ILogger<UpdateCategoryCommandHandler> logger) : IRequestHandler<UpdateCategoryCommand, CategoryResponse>
{
    public async Task<CategoryResponse> Handle(
        UpdateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var category = await dbContext.Categories
            .FindAsync([request.Id],
                cancellationToken);

        if (category is null)
        {
            throw new ResourceNotFoundException("Category not found");
        }

        if (request.Request.Name != null)
        {
            var existName = await dbContext.Categories
                .AnyAsync(x => x.Id != request.Id &&
                               x.Name == request.Request.Name,
                    cancellationToken);

            if (existName)
            {
                throw new ResourceIsAlreadyExistException("Category  with this name already exist");
            }

            category.Name = request.Request.Name;
            logger.LogInformation("Category name has changed");
        }

        if (request.Request.Description != null)
        {
            category.Description = request.Request.Description;
            logger.LogInformation("Category description has changed");
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        var key = $"CategoryById-{request.Id}";
        await cache.RemoveAsync(key, cancellationToken);

        return CategoryMappers.ToCategoryResponse(category);
    }
}