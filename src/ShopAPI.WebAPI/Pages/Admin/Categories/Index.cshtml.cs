using MediatR;
using Microsoft.AspNetCore.Mvc;
using ShopAPI.Application.Categories.Queries.GetCategoryTree;

namespace ShopAPI.WebAPI.Pages.Admin.Categories;

public class IndexModel : AdminPageModel
{
    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator, ILogger<IndexModel> logger) : base(logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    public IReadOnlyList<CategoryTreeNodeDto> Roots { get; private set; } = Array.Empty<CategoryTreeNodeDto>();
    public int TotalCount { get; private set; }

    public Task<IActionResult> OnGetAsync(CancellationToken ct) => ExecuteAsync(async () =>
    {
        ViewData["Title"] = "Категории";

        Roots = await _mediator.Send(new GetCategoryTreeQuery(), ct);
        TotalCount = CountNodes(Roots);

        return Page();
    });

    private static int CountNodes(IEnumerable<CategoryTreeNodeDto> nodes)
        => nodes.Sum(node => 1 + CountNodes(node.Children));
}
