using backend.Core.Services;
using backend.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace backend.Controllers;

[Authorize]
[ApiController]
[Route("cart")]
public class CartController(ICartService cart) : ControllerBase
{
    private int AccountId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<CartResponse>> Get(CancellationToken ct)
    {
        var summary = await cart.GetCartAsync(AccountId, ct);
        return Ok(CartResponse.From(summary));
    }

    [HttpPost("items")]
    public async Task<ActionResult<CartResponse>> Add(AddCartItemRequest request, CancellationToken ct)
    {
        try
        {
            var summary = await cart.AddProductAsync(AccountId, request.ProductId, request.Quantity, ct);
            return Ok(CartResponse.From(summary));
        }
        catch (ProductNotFoundException)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Produit introuvable");
        }
        catch (ProductUnavailableException)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Produit non disponible");
        }
    }

    [HttpPut("items/{productId:int}")]
    public async Task<ActionResult<CartResponse>> Update(int productId, UpdateCartItemRequest request, CancellationToken ct)
    {
        try
        {
            var summary = await cart.UpdateQuantityAsync(AccountId, productId, request.Quantity, ct);
            return Ok(CartResponse.From(summary));
        }
        catch (CartItemNotFoundException)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Produit absent du panier");
        }
    }

    [HttpDelete("items/{productId:int}")]
    public async Task<ActionResult<CartResponse>> Remove(int productId, CancellationToken ct)
    {
        try
        {
            var summary = await cart.RemoveProductAsync(AccountId, productId, ct);
            return Ok(CartResponse.From(summary));
        }
        catch (CartItemNotFoundException)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Produit absent du panier");
        }
    }

    [HttpDelete]
    public async Task<ActionResult<CartResponse>> Clear(CancellationToken ct)
    {
        var summary = await cart.ClearAsync(AccountId, ct);
        return Ok(CartResponse.From(summary));
    }
}