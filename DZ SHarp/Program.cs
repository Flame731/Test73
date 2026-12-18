List<string> authors = new() { "Фрэнк Герберт", "Анджей Сапковский"};
List<string> titles = new() { "Дюна", "Ведьмак"};
List<string> years = new() { "1965", "1986"};
List<string> isbns = new() { "18366", "0800"};

while (true)
{          
 Console.WriteLine("Выберите действие:");
 Console.WriteLine("1. Показать все книги");
 Console.WriteLine("2. Найти книгу (по автору, названию или ISBN)");
 Console.WriteLine("3. Выйти");

string input = Console.ReadLine();
switch(input)
    {
    case "1":
    Console.WriteLine("Список книг");
    for (int i = 0; i<titles.Count;i++)
    Console.WriteLine($"Книга: {i+1} '{authors[i]}', {titles[i]} - {years[i]} год, ISBNS-{isbns[i]}");
    break;

    case "2":
    string search = Console.ReadLine();

    break;

    case "3":
    Console.WriteLine("Выход из программы");
    return;
    }
    
}