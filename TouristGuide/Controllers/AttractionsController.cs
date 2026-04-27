using System.Linq;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Data;
using TouristGuide.Models;

namespace TouristGuide.Controllers;

public class AttractionsController
{
    public Attraction? Details(int attractionId)
    {
        using var db = new TouristGuideDbContext();
        return db.Attractions
            .Include(attraction => attraction.City)
            .AsNoTracking()
            .FirstOrDefault(attraction => attraction.Id == attractionId);
    }
}
