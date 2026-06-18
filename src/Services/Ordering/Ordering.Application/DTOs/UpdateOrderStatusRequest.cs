using System;
using System.ComponentModel.DataAnnotations;
using Ordering.Domain.Enums;

namespace Ordering.Application.DTOs
{
    /// <summary>
    /// Request DTO for updating the status of an order.
    /// </summary>
    public class UpdateOrderStatusRequest
    {
        [Required(ErrorMessage = "Order ID is required.")]
        public Guid OrderId { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public OrderStatus Status { get; set; }

        public UpdateOrderStatusRequest() { }

        public UpdateOrderStatusRequest(Guid orderId, OrderStatus status)
        {
            OrderId = orderId;
            Status = status;
        }
    }
}
