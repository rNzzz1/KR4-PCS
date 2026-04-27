using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Models;

namespace TouristGuide.Data;

public static class DatabaseSeeder
{
    public static void Initialize()
    {
        using var db = new TouristGuideDbContext();
        db.Database.EnsureCreated();

        if (db.Cities.Any())
        {
            ApplyImagePaths(db);
            return;
        }

        db.Cities.AddRange(
            new City
            {
                Name = "Москва",
                Region = "Центральная Россия",
                Population = 13_100_000,
                ShortDescription = "Столица России, город крупных музеев, театров, деловых кварталов и исторических площадей.",
                History = "Москва впервые упоминается в летописи в 1147 году. За столетия город стал центром княжества, столицей государства и одной из крупнейших европейских агломераций. В историческом ядре соседствуют кремлевские стены, купеческая застройка, сталинская архитектура и современные общественные пространства.",
                CoatOfArmsPath = "avares://TouristGuide/Assets/coat-moscow.jpg",
                PhotoPath = "avares://TouristGuide/Assets/city-moscow.jpg",
                Attractions =
                [
                    new Attraction
                    {
                        Name = "Красная площадь",
                        ShortDescription = "Главная площадь страны рядом с Кремлем, собором Василия Блаженного и ГУМом.",
                        History = "Площадь сложилась у восточной стены Кремля в конце XV века. Здесь проходили торги, государственные церемонии, праздничные шествия и важные исторические события. Сегодня это один из самых узнаваемых городских ансамблей Москвы.",
                        PhotoPath = "avares://TouristGuide/Assets/attraction-red-square.jpg",
                        WorkingHours = "Круглосуточно, при проведении мероприятий возможны ограничения",
                        TicketPrice = "Бесплатно"
                    },
                    new Attraction
                    {
                        Name = "Третьяковская галерея",
                        ShortDescription = "Крупнейшее собрание русского искусства от иконописи до живописи XX века.",
                        History = "Галерея выросла из коллекции Павла Третьякова, которую он передал Москве в 1892 году. Сегодня музей хранит произведения Рублева, Репина, Сурикова, Шишкина, Врубеля и многих других художников.",
                        PhotoPath = "avares://TouristGuide/Assets/attraction-tretyakov.jpg",
                        WorkingHours = "Вт, Ср, Вс 10:00-18:00; Чт-Сб 10:00-21:00; Пн выходной",
                        TicketPrice = "От 500 руб."
                    }
                ]
            },
            new City
            {
                Name = "Санкт-Петербург",
                Region = "Северо-Запад России",
                Population = 5_600_000,
                ShortDescription = "Город на Неве с дворцами, каналами, разводными мостами и музеями мирового уровня.",
                History = "Санкт-Петербург основан Петром I в 1703 году как новая столица и морские ворота страны. Планировка города, дворцовые ансамбли и гранитные набережные сформировали особый северный облик, который часто называют музеем под открытым небом.",
                CoatOfArmsPath = "avares://TouristGuide/Assets/coat-petersburg.jpg",
                PhotoPath = "avares://TouristGuide/Assets/city-petersburg.jpg",
                Attractions =
                [
                    new Attraction
                    {
                        Name = "Эрмитаж",
                        ShortDescription = "Один из крупнейших художественных музеев мира в ансамбле Зимнего дворца.",
                        History = "История музея началась с коллекции Екатерины II. Сегодня Эрмитаж объединяет дворцовые интерьеры и миллионы экспонатов, включая античность, западноевропейскую живопись, скульптуру и декоративно-прикладное искусство.",
                        PhotoPath = "avares://TouristGuide/Assets/attraction-hermitage.jpg",
                        WorkingHours = "Вт, Чт-Вс 11:00-19:00; Ср, Пт 11:00-20:00; Пн выходной",
                        TicketPrice = "От 500 руб."
                    },
                    new Attraction
                    {
                        Name = "Петропавловская крепость",
                        ShortDescription = "Историческое ядро города на Заячьем острове.",
                        History = "Крепость заложили в 1703 году для защиты выхода к Балтике. Со временем она стала символическим местом основания Санкт-Петербурга, музейным комплексом и панорамной точкой на Неву.",
                        PhotoPath = "avares://TouristGuide/Assets/attraction-fortress.jpg",
                        WorkingHours = "Территория 06:00-21:00; музеи по расписанию",
                        TicketPrice = "Территория бесплатно, музеи от 300 руб."
                    }
                ]
            },
            new City
            {
                Name = "Казань",
                Region = "Республика Татарстан",
                Population = 1_300_000,
                ShortDescription = "Город на Волге, где татарская и русская культуры видны в архитектуре, кухне и традициях.",
                History = "Казань известна как важный торговый и культурный центр Среднего Поволжья. После присоединения к Русскому государству город сохранил многонациональный характер, а современный центр объединяет кремлевские стены, мечети, православные храмы и университетские кварталы.",
                CoatOfArmsPath = "avares://TouristGuide/Assets/coat-kazan.jpg",
                PhotoPath = "avares://TouristGuide/Assets/city-kazan.jpg",
                Attractions =
                [
                    new Attraction
                    {
                        Name = "Казанский кремль",
                        ShortDescription = "Белокаменный кремль с башней Сююмбике, Благовещенским собором и мечетью Кул-Шариф.",
                        History = "Кремль стоит на высоком берегу Казанки и включает памятники разных эпох. Его ансамбль отражает историю города как точки встречи восточной и западной культур.",
                        PhotoPath = "avares://TouristGuide/Assets/attraction-kremlin-kazan.jpg",
                        WorkingHours = "Территория ежедневно 08:00-22:00",
                        TicketPrice = "Территория бесплатно, музеи по отдельным билетам"
                    },
                    new Attraction
                    {
                        Name = "Улица Баумана",
                        ShortDescription = "Главная пешеходная улица с кафе, сувенирами, уличными музыкантами и городской скульптурой.",
                        History = "Улица сложилась как торговая ось исторического центра. Сегодня это популярный маршрут для прогулок от площади Тукая к Кремлю.",
                        PhotoPath = "avares://TouristGuide/Assets/attraction-bauman.jpg",
                        WorkingHours = "Круглосуточно",
                        TicketPrice = "Бесплатно"
                    }
                ]
            },
            new City
            {
                Name = "Сочи",
                Region = "Краснодарский край",
                Population = 560_000,
                ShortDescription = "Курортный город у Черного моря с субтропическими парками, горами и олимпийской инфраструктурой.",
                History = "Сочи развивался как черноморский курорт с конца XIX века. Мягкий климат, санатории, парки и близость Кавказских гор сделали город круглогодичным направлением для отдыха, спорта и прогулок.",
                CoatOfArmsPath = "avares://TouristGuide/Assets/coat-sochi.jpg",
                PhotoPath = "avares://TouristGuide/Assets/city-sochi.jpg",
                Attractions =
                [
                    new Attraction
                    {
                        Name = "Дендрарий",
                        ShortDescription = "Большой парк с коллекциями субтропических растений и видами на город.",
                        History = "Парк был основан в конце XIX века и постепенно стал одной из главных зеленых достопримечательностей Сочи. Здесь собраны растения из разных регионов мира, павильоны, скульптуры и обзорные маршруты.",
                        PhotoPath = "avares://TouristGuide/Assets/attraction-arboretum.jpg",
                        WorkingHours = "Ежедневно 09:00-18:00",
                        TicketPrice = "От 320 руб."
                    },
                    new Attraction
                    {
                        Name = "Олимпийский парк",
                        ShortDescription = "Прибрежный парк со спортивными аренами, набережной и вечерним шоу фонтанов.",
                        History = "Комплекс построен к зимним Олимпийским играм 2014 года. После игр территория стала общественным пространством для прогулок, концертов, спортивных событий и семейного отдыха.",
                        PhotoPath = "avares://TouristGuide/Assets/attraction-olympic.jpg",
                        WorkingHours = "Территория ежедневно 08:00-24:00",
                        TicketPrice = "Вход на территорию бесплатный"
                    }
                ]
            });

        db.SaveChanges();
    }

    private static void ApplyImagePaths(TouristGuideDbContext db)
    {
        var cityPhotos = new Dictionary<string, string>
        {
            ["Москва"] = "avares://TouristGuide/Assets/city-moscow.jpg",
            ["Санкт-Петербург"] = "avares://TouristGuide/Assets/city-petersburg.jpg",
            ["Казань"] = "avares://TouristGuide/Assets/city-kazan.jpg",
            ["Сочи"] = "avares://TouristGuide/Assets/city-sochi.jpg"
        };

        var cityCoats = new Dictionary<string, string>
        {
            ["Москва"] = "avares://TouristGuide/Assets/coat-moscow.jpg",
            ["Санкт-Петербург"] = "avares://TouristGuide/Assets/coat-petersburg.jpg",
            ["Сочи"] = "avares://TouristGuide/Assets/coat-sochi.jpg",
            ["Казань"] = "avares://TouristGuide/Assets/coat-kazan.jpg"
        };

        var attractionPhotos = new Dictionary<string, string>
        {
            ["Красная площадь"] = "avares://TouristGuide/Assets/attraction-red-square.jpg",
            ["Третьяковская галерея"] = "avares://TouristGuide/Assets/attraction-tretyakov.jpg",
            ["Эрмитаж"] = "avares://TouristGuide/Assets/attraction-hermitage.jpg",
            ["Петропавловская крепость"] = "avares://TouristGuide/Assets/attraction-fortress.jpg",
            ["Казанский кремль"] = "avares://TouristGuide/Assets/attraction-kremlin-kazan.jpg",
            ["Улица Баумана"] = "avares://TouristGuide/Assets/attraction-bauman.jpg",
            ["Дендрарий"] = "avares://TouristGuide/Assets/attraction-arboretum.jpg",
            ["Олимпийский парк"] = "avares://TouristGuide/Assets/attraction-olympic.jpg"
        };

        foreach (var city in db.Cities)
        {
            if (cityPhotos.TryGetValue(city.Name, out var photoPath))
            {
                city.PhotoPath = photoPath;
            }

            if (cityCoats.TryGetValue(city.Name, out var coatPath))
            {
                city.CoatOfArmsPath = coatPath;
            }
        }

        foreach (var attraction in db.Attractions)
        {
            if (attractionPhotos.TryGetValue(attraction.Name, out var photoPath))
            {
                attraction.PhotoPath = photoPath;
            }
        }

        db.SaveChanges();
    }

}
