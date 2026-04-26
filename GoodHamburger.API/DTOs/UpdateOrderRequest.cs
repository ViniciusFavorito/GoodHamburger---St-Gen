using System.ComponentModel.DataAnnotations;

namespace GoodHamburger.API.DTOs;

public class UpdateOrderRequest
{
    [Required]
    [MinLength(1, ErrorMessage = "O pedido deve conter pelo menos um item.")]
    public List<int> ItemIds { get; set; } = [];
}
