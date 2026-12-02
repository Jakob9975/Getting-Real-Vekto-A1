using System;
using System.Collections.Generic;
using System.Text;

namespace WPFVekto.Models.RepairOrders
{
    public enum RepairOrderStatus
    {
        Pending,
        InProgress,
        Completetd,
    }

    public class RepairOrder
    {
        public int OrderId { get; }
        public int CustomerId { get; }
        public int BicycleId { get; }
        public string Description { get; set; }
        public DateTime Date { get; }
        public RepairOrderStatus Status { get; set; }

        public RepairOrder(int orderId, int customerId, int bicycleId, string description, DateTime date, RepairOrderStatus status)
        {
            OrderId = orderId;
            CustomerId = customerId;
            BicycleId = bicycleId;
            Description = description;
            Date = date;
            Status = status;
        }
    }
}
