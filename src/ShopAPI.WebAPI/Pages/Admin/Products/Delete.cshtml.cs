using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopAPI.Application.Products.Commands.DeleteProduct;
using ShopAPI.Application.Products.Queries.GetProductById;

namespace ShopAPI.WebAPI.Pages.Admin.Products;

public class DeleteModel : AdminPageModel
{
    private readonly IMediator _mediator;

    public DeleteModel(IMediator mediator, ILogger<DeleteModel> logger) : base(logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [BindProperty(SupportsGet = true, Name = "id")]
    public int Id { get; set; }

    public ProductDetailDto? Product { get; private set; }

    public Task<IActionResult> OnGetAsync(CancellationToken ct) => ExecuteAsync(async () =>
    {
        await LoadAsync(ct);
        return Page();
    });

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        var result = await ExecuteAsync(async () =>
        {
            await _mediator.Send(new DeleteProductCommand(Id), ct);

            TempData["Success"] = "Товар удалён вместе с изображениями";

            return RedirectToPage("/Admin/Products/Index");
        });

        if (result is PageResult)
            await LoadAsync(ct);

        return result;
    }

    private async Task LoadAsync(CancellationToken ct)
    {
        ViewData["Title"] = "Удаление товара";
        Product = await _mediator.Send(new GetProductByIdQuery(Id), ct);
    }
}
