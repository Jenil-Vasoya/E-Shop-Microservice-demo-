using System;
using System.ComponentModel.DataAnnotations;
using Delivery.Domain.Enums;

namespace Delivery.Application.DTOs
{
    /// <summary>
    /// Request DTO for updating delivery status.
    /// </summary>
    public class UpdateDeliveryStatusRequest
    {
        [Required(ErrorMessage = "Delivery ID is required.")]
        public Guid DeliveryId { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public DeliveryStatus Status { get; set; }

        public UpdateDeliveryStatusRequest() { }

        public UpdateDeliveryStatusRequest(Guid deliveryId, DeliveryStatus status)
        {
            DeliveryId = deliveryId;
            Status = status;
        }
    }
}
