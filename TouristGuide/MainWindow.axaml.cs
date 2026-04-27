using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using TouristGuide.Controllers;
using TouristGuide.Data;
using TouristGuide.Models;

namespace TouristGuide;

public partial class MainWindow : Window
{
    private readonly CultureInfo _ruCulture = CultureInfo.GetCultureInfo("ru-RU");
    private readonly Dictionary<string, Bitmap> _images = [];
    private readonly CitiesController _citiesController = new();
    private readonly AttractionsController _attractionsController = new();
    private TextBox _searchBox = null!;
    private StackPanel _cityList = null!;
    private ScrollViewer _contentHost = null!;
    private List<City> _visibleCities = [];
    private int? _selectedCityId;

    public MainWindow()
    {
        InitializeComponent();
        DatabaseSeeder.Initialize();
        BuildShell();
        RefreshCities(showHome: true);
    }

    private void BuildShell()
    {
        Background = Brush("#F4F0E8");

        var root = new Grid
        {
            RowDefinitions = new RowDefinitions("Auto,*")
        };

        root.Children.Add(CreateHeader());

        var main = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("320,*")
        };
        Grid.SetRow(main, 1);
        root.Children.Add(main);

        var sidebar = CreateSidebar();
        main.Children.Add(sidebar);

        _contentHost = new ScrollViewer
        {
            Background = Brush("#FAF8F2"),
            Padding = new Thickness(32, 24, 32, 24),
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
        };
        Grid.SetColumn(_contentHost, 1);
        main.Children.Add(_contentHost);

        Content = root;
    }

    private Control CreateHeader()
    {
        var header = new Border
        {
            Background = Brush("#22333B"),
            Padding = new Thickness(28, 18),
            Child = new Grid
            {
                ColumnDefinitions = new ColumnDefinitions("*"),
                Children =
                {
                    new StackPanel
                    {
                        Spacing = 2,
                        Children =
                        {
                            new TextBlock
                            {
                                Text = "Туристический путеводитель",
                                Foreground = Brushes.White,
                                FontSize = 24,
                                FontWeight = FontWeight.SemiBold
                            },
                            new TextBlock
                            {
                                Text = "Города, достопримечательности, история и практическая информация",
                                Foreground = Brush("#C7D4D8"),
                                FontSize = 14
                            }
                        }
                    }
                }
            }
        };

        return header;
    }

    private Control CreateSidebar()
    {
        _searchBox = new TextBox
        {
            Watermark = "Поиск по названию города",
            FontSize = 15,
            CornerRadius = new CornerRadius(8),
            Margin = new Thickness(0, 8, 0, 16)
        };
        _searchBox.TextChanged += (_, _) => RefreshCities(showHome: true);

        _cityList = new StackPanel { Spacing = 10 };

        return new Border
        {
            Background = Brush("#EDE6DA"),
            Padding = new Thickness(18),
            BorderBrush = Brush("#D8CCBC"),
            BorderThickness = new Thickness(0, 0, 1, 0),
            Child = new DockPanel
            {
                LastChildFill = true,
                Children =
                {
                    DockTop(new StackPanel
                    {
                        Children =
                        {
                            new TextBlock
                            {
                                Text = "Города",
                                FontSize = 20,
                                FontWeight = FontWeight.SemiBold,
                                Foreground = Brush("#22333B")
                            },
                            _searchBox
                        }
                    }),
                    new ScrollViewer
                    {
                        Content = _cityList
                    }
                }
            }
        };
    }

    private static Control DockTop(Control control)
    {
        DockPanel.SetDock(control, Dock.Top);
        return control;
    }

    private void RefreshCities(bool showHome)
    {
        _visibleCities = _citiesController.Index(_searchBox.Text ?? string.Empty);
        RenderCityList();

        if (showHome)
        {
            _selectedCityId = null;
            ShowHome();
        }
    }

    private void RenderCityList()
    {
        _cityList.Children.Clear();

        if (_visibleCities.Count == 0)
        {
            _cityList.Children.Add(new TextBlock
            {
                Text = "Город не найден",
                Foreground = Brush("#6E6258"),
                FontSize = 14,
                Margin = new Thickness(4, 10)
            });
            return;
        }

        foreach (var city in _visibleCities)
        {
            var selected = _selectedCityId == city.Id;
            _cityList.Children.Add(CreateCityListButton(city, selected));
        }
    }

    private Control CreateCityListButton(City city, bool selected)
    {
        var button = new Button
        {
            Padding = new Thickness(0),
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            Background = Brushes.Transparent,
            BorderBrush = Brushes.Transparent,
            Cursor = new Cursor(StandardCursorType.Hand),
            Content = new Border
            {
                Background = selected ? Brush("#DDE7E3") : Brushes.White,
                BorderBrush = selected ? Brush("#2E6F64") : Brush("#D6CDC1"),
                BorderThickness = new Thickness(selected ? 2 : 1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(10),
                Child = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitions("82,*"),
                    Children =
                    {
                        CreatePhoto(city.PhotoPath, 82, 64),
                        new StackPanel
                        {
                            Margin = new Thickness(12, 0, 0, 0),
                            Spacing = 3,
                            Children =
                            {
                                new TextBlock
                                {
                                    Text = city.Name,
                                    FontSize = 16,
                                    FontWeight = FontWeight.SemiBold,
                                    Foreground = Brush("#22333B")
                                },
                                new TextBlock
                                {
                                    Text = city.Region,
                                    FontSize = 12,
                                    Foreground = Brush("#6E6258"),
                                    TextWrapping = TextWrapping.Wrap
                                },
                                new TextBlock
                                {
                                    Text = $"{city.Population.ToString("N0", _ruCulture)} чел.",
                                    FontSize = 12,
                                    Foreground = Brush("#8A5A44")
                                }
                            }
                        }
                    }
                }
            }
        };

        Grid.SetColumn((Control)((Grid)((Border)button.Content!).Child!).Children[1], 1);
        button.Click += (_, _) => ShowCity(city.Id);
        return button;
    }

    private void ShowHome()
    {
        var panel = CreatePagePanel(22);

        panel.Children.Add(new TextBlock
        {
            Text = "Главная страница",
            FontSize = 30,
            FontWeight = FontWeight.SemiBold,
            Foreground = Brush("#22333B")
        });

        panel.Children.Add(new TextBlock
        {
            Text = "Выберите город, чтобы открыть подробную информацию, герб и список достопримечательностей.",
            FontSize = 16,
            Foreground = Brush("#5B534B"),
            TextWrapping = TextWrapping.Wrap
        });

        var cards = new WrapPanel
        {
            HorizontalAlignment = HorizontalAlignment.Left
        };

        foreach (var city in _visibleCities)
        {
            cards.Children.Add(CreateCityCard(city));
        }

        panel.Children.Add(cards);
        SetPageContent(panel);
    }

    private Control CreateCityCard(City city)
    {
        var button = new Button
        {
            Width = 270,
            Margin = new Thickness(0, 0, 16, 16),
            Padding = new Thickness(0),
            Background = Brushes.Transparent,
            BorderBrush = Brushes.Transparent,
            Cursor = new Cursor(StandardCursorType.Hand),
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            Content = new Border
            {
                Background = Brushes.White,
                BorderBrush = Brush("#D6CDC1"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                ClipToBounds = true,
                Child = new StackPanel
                {
                    Children =
                    {
                        CreatePhoto(city.PhotoPath, 270, 150),
                        new StackPanel
                        {
                            Spacing = 8,
                            Margin = new Thickness(14),
                            Children =
                            {
                                new TextBlock
                                {
                                    Text = city.Name,
                                    FontSize = 20,
                                    FontWeight = FontWeight.SemiBold,
                                    Foreground = Brush("#22333B")
                                },
                                Badge(city.Region),
                                new TextBlock
                                {
                                    Text = $"{city.Population.ToString("N0", _ruCulture)} жителей",
                                    Foreground = Brush("#8A5A44"),
                                    FontSize = 13
                                },
                                new TextBlock
                                {
                                    Text = city.ShortDescription,
                                    Foreground = Brush("#5B534B"),
                                    FontSize = 13,
                                    TextWrapping = TextWrapping.Wrap,
                                    MaxHeight = 70
                                }
                            }
                        }
                    }
                }
            }
        };

        button.Click += (_, _) => ShowCity(city.Id);
        return button;
    }

    private void ShowCity(int cityId)
    {
        var city = _citiesController.Details(cityId);
        if (city is null)
        {
            ShowHome();
            return;
        }

        _selectedCityId = city.Id;
        RenderCityList();

        var panel = CreatePagePanel(18);
        panel.Children.Add(BackButton("‹ К списку городов", ShowHomeFromBack));
        panel.Children.Add(CreatePhoto(city.PhotoPath, double.NaN, 230));

        panel.Children.Add(new TextBlock
        {
            Text = city.Name,
            FontSize = 34,
            FontWeight = FontWeight.SemiBold,
            Foreground = Brush("#22333B")
        });

        var meta = new WrapPanel();
        meta.Children.Add(Badge(city.Region));
        meta.Children.Add(Badge($"{city.Population.ToString("N0", _ruCulture)} жителей"));
        panel.Children.Add(meta);

        var info = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,190"),
            ColumnSpacing = 24
        };

        info.Children.Add(new TextBlock
        {
            Text = city.History,
            FontSize = 15,
            LineHeight = 23,
            Foreground = Brush("#3D3832"),
            TextWrapping = TextWrapping.Wrap
        });

        var coat = new Border
        {
            Background = Brushes.White,
            BorderBrush = Brush("#D6CDC1"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(14),
            Child = new StackPanel
            {
                Spacing = 10,
                Children =
                {
                    new TextBlock
                    {
                        Text = "Герб",
                        FontSize = 16,
                        FontWeight = FontWeight.SemiBold,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        Foreground = Brush("#22333B")
                    },
                    CreatePhoto(city.CoatOfArmsPath, 150, 170)
                }
            }
        };
        Grid.SetColumn(coat, 1);
        info.Children.Add(coat);
        panel.Children.Add(info);

        panel.Children.Add(new TextBlock
        {
            Text = "Достопримечательности",
            FontSize = 24,
            FontWeight = FontWeight.SemiBold,
            Foreground = Brush("#22333B"),
            Margin = new Thickness(0, 10, 0, 0)
        });

        var attractions = new WrapPanel();
        foreach (var attraction in city.Attractions.OrderBy(attraction => attraction.Name))
        {
            attractions.Children.Add(CreateAttractionCard(attraction));
        }

        panel.Children.Add(attractions);
        SetPageContent(panel);
    }

    private void ShowHomeFromBack()
    {
        _selectedCityId = null;
        RenderCityList();
        ShowHome();
    }

    private Control CreateAttractionCard(Attraction attraction)
    {
        var button = new Button
        {
            Width = 300,
            Margin = new Thickness(0, 0, 16, 16),
            Padding = new Thickness(0),
            Background = Brushes.Transparent,
            BorderBrush = Brushes.Transparent,
            Cursor = new Cursor(StandardCursorType.Hand),
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            Content = new Border
            {
                Background = Brushes.White,
                BorderBrush = Brush("#D6CDC1"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                ClipToBounds = true,
                Child = new StackPanel
                {
                    Children =
                    {
                        CreatePhoto(attraction.PhotoPath, 300, 145),
                        new StackPanel
                        {
                            Margin = new Thickness(14),
                            Spacing = 8,
                            Children =
                            {
                                new TextBlock
                                {
                                    Text = attraction.Name,
                                    FontSize = 19,
                                    FontWeight = FontWeight.SemiBold,
                                    Foreground = Brush("#22333B"),
                                    TextWrapping = TextWrapping.Wrap
                                },
                                new TextBlock
                                {
                                    Text = attraction.ShortDescription,
                                    Foreground = Brush("#5B534B"),
                                    FontSize = 13,
                                    TextWrapping = TextWrapping.Wrap,
                                    MaxHeight = 76
                                },
                                Badge("Подробнее")
                            }
                        }
                    }
                }
            }
        };

        button.Click += (_, _) => ShowAttraction(attraction.Id);
        return button;
    }

    private void ShowAttraction(int attractionId)
    {
        var attraction = _attractionsController.Details(attractionId);
        if (attraction is null || attraction.City is null)
        {
            ShowHome();
            return;
        }

        _selectedCityId = attraction.CityId;
        RenderCityList();

        var panel = CreatePagePanel(18);
        panel.Children.Add(BackButton($"‹ {attraction.City.Name}", () => ShowCity(attraction.CityId)));
        panel.Children.Add(CreatePhoto(attraction.PhotoPath, double.NaN, 240));

        panel.Children.Add(new TextBlock
        {
            Text = attraction.Name,
            FontSize = 34,
            FontWeight = FontWeight.SemiBold,
            Foreground = Brush("#22333B"),
            TextWrapping = TextWrapping.Wrap
        });

        panel.Children.Add(Badge(attraction.City.Name));

        var details = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,260"),
            ColumnSpacing = 24
        };

        details.Children.Add(new TextBlock
        {
            Text = attraction.History,
            FontSize = 15,
            LineHeight = 23,
            Foreground = Brush("#3D3832"),
            TextWrapping = TextWrapping.Wrap
        });

        var facts = new Border
        {
            Background = Brush("#EEF3F0"),
            BorderBrush = Brush("#CAD8D2"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(18),
            Child = new StackPanel
            {
                Spacing = 16,
                Children =
                {
                    Fact("Часы работы", attraction.WorkingHours),
                    Fact("Стоимость", attraction.TicketPrice)
                }
            }
        };

        Grid.SetColumn(facts, 1);
        details.Children.Add(facts);
        panel.Children.Add(details);
        SetPageContent(panel);
    }

    private static StackPanel CreatePagePanel(double spacing)
    {
        return new StackPanel
        {
            Spacing = spacing,
            Margin = new Thickness(0, 0, 0, 80)
        };
    }

    private void SetPageContent(Control content)
    {
        _contentHost.Offset = Vector.Zero;
        _contentHost.Content = content;
    }

    private Control BackButton(string text, Action action)
    {
        var buttonBorder = new Border
        {
            Background = Brush("#FFFFFF"),
            BorderBrush = Brush("#D6CDC1"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(14, 8),
            Child = new TextBlock
            {
                Text = text,
                Foreground = Brush("#2E6F64"),
                FontWeight = FontWeight.SemiBold
            }
        };

        var button = new Button
        {
            Content = buttonBorder,
            Padding = new Thickness(0),
            Background = Brushes.Transparent,
            BorderBrush = Brushes.Transparent,
            Cursor = new Cursor(StandardCursorType.Hand),
            HorizontalAlignment = HorizontalAlignment.Left
        };

        button.PointerEntered += (_, _) =>
        {
            buttonBorder.Background = Brush("#EEF3F0");
            buttonBorder.BorderBrush = Brush("#2E6F64");
        };
        button.PointerExited += (_, _) =>
        {
            buttonBorder.Background = Brush("#FFFFFF");
            buttonBorder.BorderBrush = Brush("#D6CDC1");
        };
        button.Click += (_, _) => action();
        return button;
    }

    private Control Fact(string title, string value)
    {
        return new StackPanel
        {
            Spacing = 5,
            Children =
            {
                new TextBlock
                {
                    Text = title,
                    FontSize = 13,
                    FontWeight = FontWeight.SemiBold,
                    Foreground = Brush("#2E6F64")
                },
                new TextBlock
                {
                    Text = value,
                    FontSize = 14,
                    Foreground = Brush("#22333B"),
                    TextWrapping = TextWrapping.Wrap
                }
            }
        };
    }

    private Border Badge(string text)
    {
        return new Border
        {
            Background = Brush("#F2E3C6"),
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(10, 5),
            Margin = new Thickness(0, 0, 8, 8),
            Child = new TextBlock
            {
                Text = text,
                FontSize = 12,
                Foreground = Brush("#6C4B2E"),
                FontWeight = FontWeight.SemiBold
            }
        };
    }

    private Border CreatePhoto(string assetPath, double width, double height)
    {
        return new Border
        {
            Width = double.IsNaN(width) ? double.NaN : width,
            Height = height,
            CornerRadius = new CornerRadius(8),
            ClipToBounds = true,
            Background = Brush("#D8CCBC"),
            Child = new Image
            {
                Source = LoadImage(assetPath),
                Stretch = Stretch.UniformToFill
            }
        };
    }

    private Bitmap LoadImage(string assetPath)
    {
        if (_images.TryGetValue(assetPath, out var image))
        {
            return image;
        }

        using var stream = AssetLoader.Open(new Uri(assetPath));
        image = new Bitmap(stream);
        _images[assetPath] = image;
        return image;
    }

    private static IBrush Brush(string color)
    {
        return new SolidColorBrush(Color.Parse(color));
    }
}
