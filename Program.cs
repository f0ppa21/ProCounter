string[] firstNames =
[
    "Anna", "Erik", "Maria", "Lars", "Karin",
    "Johan", "Eva", "Anders", "Sara", "Per"
];

string[] lastNames =
[
    "Andersson", "Johansson", "Karlsson", "Nilsson", "Eriksson",
    "Larsson", "Olsson", "Persson", "Svensson", "Gustafsson"
];

string[] cities =
[
    "Oslo", "Bergen", "Trondheim", "Stavanger", "Drammen",
    "Fredrikstad", "Kristiansand", "Tromsø", "Ålesund", "Bodø"
];

Console.OutputEncoding = System.Text.Encoding.UTF8;

// One row per first name; last name, age and city are picked at random.
for (int i = 0; i < firstNames.Length; i++)
{
    string lastName = lastNames[Random.Shared.Next(lastNames.Length)];
    int age = Random.Shared.Next(1, 101); // Upper bound is exclusive: ages 1–100.
    string city = cities[Random.Shared.Next(cities.Length)];
    Console.WriteLine($"{i + 1}. {firstNames[i]} {lastName}, {age}, {city}");
}
