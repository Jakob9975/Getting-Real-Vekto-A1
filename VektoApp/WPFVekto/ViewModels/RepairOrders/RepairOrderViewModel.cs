using System;
using System.Collections.Generic;
using System.Text;
using WPFVekto.Models.RepairOrders;

namespace WPFVekto.ViewModels.RepairOrders
{
    public class RepairOrderViewModel
    {
        private RepairOrder _repairOrder;
        public int OrderId { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; }
        public RepairOrderStatus Status { get; set; }

        public RepairOrderViewModel(RepairOrder repairOrder)
        {
            _repairOrder = repairOrder;
            OrderId = repairOrder.OrderId;
            Description = repairOrder.Description;
            Date = repairOrder.Date;
            Status = repairOrder.Status;
        }

        public void DeleteRepairOder(RepairOrderRepository orderRepo)
        {
            orderRepo.DeleteRepairOrder(OrderId);
        }
    }
}
