using MediatR;

namespace ShopAPI.Application.Products.Commands.ToggleProductActive;

public record ToggleProductActiveCommand(int ProductId) : IRequest;