using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopAPI.Application.Attributes.Queries.GetAttributesList;
using ShopAPI.Application.Categories.Queries.GetCategoryTree;
using ShopAPI.Application.Products.Queries.GetProductsList;

namespace ShopAPI.WebAPI.Pages.Admin.Home;

public class IndexModel : AdminPageModel
{
    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator, ILogger<IndexModel> logger) : base(logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    public int CategoryCount { get; private set; }
    public int AttributeCount { get; private set; }
    public int ProductCount { get; private set; }

    public Task<IActionResult> OnGetAsync(CancellationToken ct)
    {
        return ExecuteAsync(async () =>
        {
            var tree = await _mediator.Send(new GetCategoryTreeQuery(), ct);
            CategoryCount = CountNodes(tree);

            // Для счётчиков достаточно одной записи: TotalCount возвращается отдельно.
            var attributes = await _mediator.Send(new GetAttributesListQuery(null, 1, 1), ct);
            AttributeCount = attributes.TotalCount;

            var products = await _mediator.Send(new GetProductsListQuery(null, null, null, 1, 1), ct);
            ProductCount = products.TotalCount;

            ViewData["Title"] = "Дашборд";

            return Page();
        });
    }

    private static int CountNodes(IEnumerable<CategoryTreeNodeDto> nodes)
        => nodes.Sum(node => 1 + CountNodes(node.Children));
}
