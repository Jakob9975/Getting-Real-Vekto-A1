using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace WPFVekto.Models.RepairOrders
{
    public class RepairOrderRepository : IPersistence
    {
        private List<RepairOrder> _repairOrderList;
        private int _nextRepairOrderId = 1;

        public RepairOrderRepository()
        {
            _repairOrderList = new List<RepairOrder>();
        }

        public List<RepairOrder> GetAllRepairOrders()
        {
            return _repairOrderList;
        }

        public RepairOrder? GetRepairOrder(int repairOderId)
        {
            foreach (RepairOrder repairOrder in _repairOrderList)
            {
                if (repairOrder.OrderId == repairOderId)
                    return repairOrder;
            }
            return null;
        }

        public RepairOrder CreateRepairOrder(int customerId, int bicycleId, string description, DateTime date, RepairOrderStatus status)
        {
            if (customerId < 1 &&
                bicycleId < 1 &&
                !string.IsNullOrEmpty(description))
            {
                RepairOrder newOrder = new RepairOrder(_nextRepairOrderId, customerId, bicycleId, description, date, status);
                _nextRepairOrderId += 1;
                _repairOrderList.Add(newOrder);
                return newOrder;
            }
            else
                throw (new ArgumentException("Not all arguments are valid"));
        }

        public void UpdateRepairOrder(int orderId, string description, RepairOrderStatus status)
        {
            // Get the repair order macthing the id
            RepairOrder? foundOrder = this.GetRepairOrder(orderId);

            if (foundOrder is not null)
            {
                if (!string.IsNullOrEmpty(description))
                {
                    // Update only the changed values
                    if (description != foundOrder.Description)
                        foundOrder.Description = description;
                    if (status != foundOrder.Status)
                        foundOrder.Status = status;
                }
                else
                    throw (new ArgumentException("Not all arguments are valid"));
            }
            else
                throw (new ArgumentException($"RepairOrder with ID '{orderId}' not found!"));
        }

        public void DeleteRepairOrder(int orderId)
        {
            RepairOrder? foundOrder = this.GetRepairOrder(orderId);

            if (foundOrder is not null)
                _repairOrderList.Remove(foundOrder);
            else
                throw (new ArgumentException($"RepairOrder with ID '{orderId}' not found!"));
        }

        public void SaveToFile(string path)
        {
            string tempPath = path + ".tmp";

            using (StreamWriter writer = new StreamWriter(tempPath))
            {
                foreach (RepairOrder order in _repairOrderList)
                {
                    writer.WriteLine(
                        $"{order.OrderId};{order.CustomerId};{order.BicycleId};{order.Description};" +
                        $"{order.Date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)};{order.Status}");
                }
            }

            File.Move(tempPath, path, overwrite: true);
        }

        public void LoadFromFile(string path)
        {
            _repairOrderList.Clear();
            _nextRepairOrderId = 1;

            if (!File.Exists(path))
            {
                return;
            }

            using (StreamReader reader = new StreamReader(path))
            {
                string? line;

                while ((line = reader.ReadLine()) is not null)
                {
                    string[] fields = line.Split(';');

                    int orderId = int.Parse(fields[0]);
                    int customerId = int.Parse(fields[1]);
                    int bicycleId = int.Parse(fields[2]);
                    string description = fields[3];
                    DateTime date = DateTime.ParseExact(fields[4], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                    RepairOrderStatus status = Enum.Parse<RepairOrderStatus>(fields[5]);

                    _repairOrderList.Add(
                        new RepairOrder(orderId, customerId, bicycleId, description, date, status));

                    if (orderId >= _nextRepairOrderId)
                    {
                        _nextRepairOrderId = orderId + 1;
                    }
                }
            }
        }
    }
}
