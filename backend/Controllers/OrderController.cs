using backend.Core.Services;
using backend.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace backend.Controllers;

[Authorize]
[ApiController]
[Route("orders")]
public class OrderController(IOrderService orders) : ControllerBase
{
    private int AccountId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<List<OrderResponse>>> GetAll(CancellationToken ct)
    {
        var list = await orders.GetOrdersAsync(AccountId, ct);
        return Ok(list.Select(OrderResponse.From).ToList());
    }

    [HttpPost("checkout")]
    public async Task<ActionResult<OrderResponse>> Checkout(CheckoutRequest request, CancellationToken ct)
    {
        try
        {
            var order = await orders.CheckoutAsync(AccountId, request.ToCommand(), ct);
            return Ok(OrderResponse.From(order));
        }
        catch (EmptyCartException)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Le panier est vide");
        }
    }

    [HttpPut("{orderId}/status")]
    public async Task<IActionResult> UpdateStatus(int orderId, UpdateOrderStatusRequest request, CancellationToken ct)
    {
        await orders.UpdateStatusAsync(orderId, request.Status, ct);

        return NoContent();
    }
}