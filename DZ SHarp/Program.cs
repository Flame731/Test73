using System;

string[,] test = new string[5,4];
int count = 0;

while(true)
{
Console.WriteLine("Выбери пункт:");
Console.WriteLine("1: Добавить книгу:");
Console.WriteLine("2: Показать книги:");
Console.WriteLine("3: Выход:");


string test1 = Console.ReadLine();

switch(test1)
{
    case "1":
    if (count < test.GetLength(0))
        {
        Console.WriteLine("Введите данные:");
        }
    else
        {
        Console.WriteLine("Вы больше не можите добавить книгу, нет места!");
        break;  
        }
Console.WriteLine("Введи имя автора:");
test[count,0] = Console.ReadLine();
Console.WriteLine("Введи название книги:");
test[count,1] = Console.ReadLine();
Console.WriteLine("Введи год издания:");
test[count,2] = Console.ReadLine();
Console.WriteLine("Введи ISBN:");
test[count,3] = Console.ReadLine();
count++;
break;

case "2":
Console.WriteLine("Вот список доступных книг:");
for (int i=0; i<count; i++) 
{
Console.WriteLine($"книга: №{i+1} Имя: {test[i,0]}. Название: {test[i,1]}. Год: {test[i,2]}. ISBN: {test[i,3]}.");
}
break;

case "3":
Console.WriteLine("Выход");
return;
}
}