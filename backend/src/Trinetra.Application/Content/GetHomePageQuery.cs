using MediatR;
using Microsoft.EntityFrameworkCore;
using Trinetra.Application.Common;

namespace Trinetra.Application.Content;

public sealed record GetHomePageQuery(string Locale) : IRequest<HomePageDto>;

public sealed class GetHomePageHandler : IRequestHandler<GetHomePageQuery, HomePageDto>
{
    private readonly IAppDbContext dbContext;

    public GetHomePageHandler(IAppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<HomePageDto> Handle(GetHomePageQuery request, CancellationToken cancellationToken)
    {
        var services = await dbContext.Services
            .OrderBy(x => x.SortOrder)
            .Take(6)
            .Select(x => new ServiceDto(x.Id, x.Title, x.Slug, x.Summary, x.Icon))
            .ToListAsync(cancellationToken);

        return new HomePageDto(
            "TRINETRA IT SOLUTIONS",
            "Transforming Ideas into Digital Success",
            services,
            new[] { "Healthcare", "Finance", "Manufacturing", "Retail", "Education", "Logistics" },
            new[] { "Angular", ".NET", "Azure", "SQL Server", "AI", "Power BI" });
    }
}

