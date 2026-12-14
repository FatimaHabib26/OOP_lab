using System;

namespace TransportManagementSystem02.Models
{
    public class Bus
    {
        public int BusId { get; set; }
        public string BusNumber { get; set; } = string.Empty;
        public string RouteName { get; set; } = string.Empty;
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
        public string Status { get; set; } = "Active";

        public Bus()
        {
        }

        public Bus(int busId, string busNumber, string routeName, int totalSeats, int availableSeats, string status = "Active")
        {
            BusId = busId;
            BusNumber = busNumber;
            RouteName = routeName;
            TotalSeats = totalSeats;
            AvailableSeats = availableSeats;
            Status = status;
        }
    }
}