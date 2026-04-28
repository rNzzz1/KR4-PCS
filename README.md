# Практическое занятие 4

Реализация туристического путеводителя сделана как настольное приложение на Avalonia для macOS.

## Что реализовано

- список городов на главной странице;
- поиск города по названию;
- карточка города с названием, регионом, населением, историей, гербом, фотографией и списком достопримечательностей;
- карточка достопримечательности с названием, историей, фотографией, часами работы и стоимостью посещения;
- модели `City` и `Attraction`;
- контроллеры `CitiesController` и `AttractionsController`;
- хранение данных в SQLite через Entity Framework Core;
- локальные изображения в ресурсах приложения.

## Запуск

```bash
dotnet run --project TouristGuide/TouristGuide.csproj
```

База данных создается автоматически при первом запуске:

```text
~/Library/Application Support/TouristGuide/tourist-guide.db
```

## Практическое занятие 5

Реализация интерактивной системы управления производством находится в проекте `ProductionManagement`.

Что реализовано:

- ASP.NET Core MVC приложение;
- SQLite база данных через Entity Framework Core;
- модели `Product`, `ProductionLine`, `Material`, `ProductMaterial`, `WorkOrder`;
- панель материалов с низкими остатками, добавлением и пополнением;
- панель продуктов с поиском, фильтром по категориям и привязкой материалов;
- панель заказов с созданием заказа, расчетом сроков, запуском и отменой;
- интерактивная панель линий со статусом, текущим продуктом, прогрессом, эффективностью и расписанием;
- API из задания: `/api/materials`, `/api/products`, `/api/lines`, `/api/orders`, `/api/calculate/production`.

Запуск:

```bash
dotnet run --project ProductionManagement/ProductionManagement.csproj --urls http://localhost:5085
```

После запуска открой:

```text
http://localhost:5085
```

База данных создается автоматически в папке проекта:

```text
ProductionManagement/production-management.db
```
