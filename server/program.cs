using System.Collections;
string name = "Абдулин Ринат Рушанович";
int grup = 233;
DateTime now = DateTime.Now;
Console.WriteLine($"ФИО главного разработчика: {name}\nГруппа: ISP-{grup}\nТекущая дата и время: {now}\n");
Console.WriteLine("Приветсвую вас в BACKEND!");
Console.WriteLine("Меню:\n1 - Показать ФИО\n2 - Группу\n3 - Показать дату\n4 - Выход");
Console.Write(":");
int num = int.Parse(Console.ReadLine());
switch (num)
{
    case 1:
        Console.WriteLine(name);
        break;
    case 2:
        Console.WriteLine(grup);
        break;
    case 3:
        Console.WriteLine(now);
        break;
    case 4:
        break;
}


