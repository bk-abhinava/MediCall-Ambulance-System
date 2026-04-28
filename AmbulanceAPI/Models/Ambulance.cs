namespace AmbulanceAPI.Models
{
    public class Ambulance
    {
        public int Id { get; set; }
        public string VehicleNumber { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }
    }
}