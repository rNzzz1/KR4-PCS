using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Data;
using TouristGuide.Models;

namespace TouristGuide.Controllers;

public class CitiesController
{
    public List<City> Index(string searchText = "")
    {
        using var db = new TouristGuideDbContext();
        var cities = db.Cities
            .Include(city => city.Attractions)
            .AsNoTracking()
            .ToList();

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            cities = cities
                .Where(city => city.Name.Contains(searchText.Trim(), StringComparison.CurrentCultureIgnoreCase))
                .ToList();
        }

        return cities.OrderBy(city => city.Name).ToList();
    }

    public City? Details(int cityId)
    {
        using var db = new TouristGuideDbContext();
        return db.Cities
            .Include(city => city.Attractions)
            .AsNoTracking()
            .FirstOrDefault(city => city.Id == cityId);
    }
}
