string[] firstNames =
[
    "Nora", "Jakob", "Ingrid", "Håkon", "Sigrid",
    "Ole", "Solveig", "Bjørn", "Kari", "Knut",
    "Astrid", "Sindre"
];

string[] lastNames =
[
    "Hansen", "Johansen", "Olsen", "Larsen", "Andersen",
    "Pedersen", "Nilsen", "Kristiansen", "Jensen", "Berg"
];

string[] cities =
[
    "Oslo", "Bergen", "Trondheim", "Stavanger", "Drammen",
    "Fredrikstad", "Kristiansand", "Tromsø", "Ålesund", "Bodø",
    "Lillehammer", "Hamar"
];

Console.OutputEncoding = System.Text.Encoding.UTF8;

// One row per first name; last name, age and city are picked at random.
for (int i = 0; i < firstNames.Length; i++)
{
    string lastName = lastNames[Random.Shared.Next(lastNames.Length)];
    int age = Random.Shared.Next(1, 106); // Upper bound is exclusive: ages 1–105.
    string city = cities[Random.Shared.Next(cities.Length)];
    Console.WriteLine($"{i + 1}. {firstNames[i]} {lastName}, {age}, {city}");
}
