using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopAPI.Application.Attributes.Commands.CreateCategoryAttribute;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.WebAPI.Pages.Admin.Attributes;

public class CreateModel : AdminPageModel
{
    private readonly IMediator _mediator;

    public CreateModel(IMediator mediator, ILogger<CreateModel> logger) : base(logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public void OnGet() => ViewData["Title"] = "Новый атрибут";

    public Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        ViewData["Title"] = "Новый атрибут";

        // Единица измерения имеет смысл только для числовых атрибутов.
        var unit = Input.ValueType == "Decimal" && !string.IsNullOrWhiteSpace(Input.Unit)
            ? Input.Unit.Trim()
            : null;

        return ExecuteAsync(async () =>
        {
            await _mediator.Send(
                new CreateCategoryAttributeCommand(Input.Name, Input.ValueType, unit), ct);

            TempData["Success"] = $"Атрибут «{Input.Name.Trim()}» создан";

            return RedirectToPage("/Admin/Attributes/Index");
        });
    }

    protected override string GetErrorKey(Exception exception) => exception switch
    {
        // Имя проверяется ещё в домене (AttributeDomainService → AttributePolicy),
        // а 23505 на ux_category_attributes_name — страховка от гонки.
        DomainException { ErrorCode: "Attribute.NameNotUnique" } => "Input.Name",
        DomainException { ErrorCode: "Attribute.IncompatibleUnit" } => "Input.Unit",
        ConflictException => "Input.Name",
        _ => string.Empty,
    };

    public class InputModel
    {
        public string Name { get; set; } = string.Empty;

        public string ValueType { get; set; } = "Text";

        public string? Unit { get; set; }
    }
}
