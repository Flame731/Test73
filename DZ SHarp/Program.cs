using System;

Console.WriteLine("Привет, выбери пункт:");
Console.WriteLine("1: Добавить книгу");
Console.WriteLine("2: Показать книги");
Console.WriteLine("3: Выход");

string[,] test = new string[5,4];

string test1 = Console.ReadLine();
switch(test1)
{
    case "1":
Console.WriteLine("Введи имя автора");
test[0,0] = Console.ReadLine();
Console.WriteLine("Введи название книги");
test[0,1] = Console.ReadLine();
Console.WriteLine("Введи год издания");
test[0,2] = Console.ReadLine();
Console.WriteLine("Введи ISBN");
test[0,3] = Console.ReadLine();
break;

case "2":
Console.WriteLine("Выбери книгу 1-5");
break;

case "3":
Console.WriteLine("Выход");
return;
}

Console.WriteLine($"книга 1: Имя-{test[0,0]} Название-{test[0,1]} Год-{test[0,2]} ISBN-{test[0,3]}");