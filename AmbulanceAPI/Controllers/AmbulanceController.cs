using AmbulanceAPI.Services;
using Microsoft.AspNetCore.Mvc;
using AmbulanceAPI.Data;
using AmbulanceAPI.Models;
using System.Linq;

namespace AmbulanceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AmbulanceController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly RouteService _routeService;

        public AmbulanceController(ApplicationDbContext context, RouteService routeService)
        {
            _context = context;
            _routeService = routeService;
        }

        // ✅ GET ALL
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Ambulances.ToList());
        }

        // ✅ POST
        [HttpPost]
        public IActionResult AddAmbulance([FromBody] Ambulance ambulance)
        {
            _context.Ambulances.Add(ambulance);
            _context.SaveChanges();
            return Ok(ambulance);
        }

        // ✅ NEAREST
        [HttpGet("dispatch")]
public IActionResult Dispatch(double lat, double lng)
{
    var available = _context.Ambulances
        .Where(a => a.Status == "Available")
        .ToList();

    if (!available.Any())
        return NotFound("No ambulances available");

    var nearest = available
        .OrderBy(a => Distance(lat, lng, a.Latitude, a.Longitude))
        .First();

    return Ok(new
    {
        ambulanceId = nearest.Id,
        vehicleNumber = nearest.VehicleNumber,
        distance = Distance(lat, lng, nearest.Latitude, nearest.Longitude),
        location = new
        {
            nearest.Latitude,
            nearest.Longitude
        },
        status = nearest.Status,
        type = nearest.Type
    });
}

        // ✅ ROUTE API (FIXED POSITION)
        [HttpGet("route")]
        public IActionResult GetRoute(string start, string end)
        {
            var result = _routeService.GetShortestPath(start, end);

            return Ok(new
            {
                distance = result.distance,
                path = result.path
            });
        }

        // ✅ DISTANCE FUNCTION
       private double Distance(double lat1, double lon1, double lat2, double lon2)
{
    var R = 6371; // km
    var dLat = (lat2 - lat1) * Math.PI / 180;
    var dLon = (lon2 - lon1) * Math.PI / 180;

    var a =
        Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
        Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
        Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

    var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    return R * c;
}

[HttpPost("book/{id}")]
public IActionResult BookAmbulance(int id)
{
    var ambulance = _context.Ambulances.Find(id);

    if (ambulance == null)
        return NotFound();

    ambulance.Status = "Busy";
    _context.SaveChanges();

    return Ok(new { message = "Ambulance booked" });
}
    }
}