// See https://aka.ms/new-console-template for more information

using System;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

/*
using System;        // Базові класи 
using System.Text;   // Для роботи з текстом

BasicStringFunctionality(); // Виклик методу

static void BasicStringFunctionality()
{
    Console.WriteLine("=> Basic String functionality:"); // Заголовок

    string firstName = "Freddy"; // Оголошення рядка

    Console.WriteLine("Value of firstName: {0}", firstName); // Вивід значення
    Console.WriteLine("firstName has {0} characters.", firstName.Length); // Довжина рядка
    Console.WriteLine("firstName in uppercase: {0}", firstName.ToUpper()); // Верхній регістр
    Console.WriteLine("firstName in lowercase: {0}", firstName.ToLower()); // Нижній регістр

    // Перевірка наявності символу "y"
    Console.WriteLine("firstName contains the letter y?: {0}",
      firstName.Contains("y"));

    // Видалення "dy" з рядка
    Console.WriteLine("New first name: {0}", firstName.Replace("dy", ""));

    Console.WriteLine(); // Порожній рядок
}
*/

/*
static void SwitchOnEnumExample()
{
    Console.Write("Enter your favorite day of the week: "); // Запит вводу

    DayOfWeek favDay; // Змінна типу enum (день тижня)

    try
    {
        // Перетворення введеного рядка в enum DayOfWeek
        favDay = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), Console.ReadLine());
    }
    catch (Exception)
    {
        Console.WriteLine("Bad input!"); // Помилка вводу
        return; // Вихід з методу
    }

    // Вибір дії залежно від дня тижня
    switch (favDay)
    {
        case DayOfWeek.Sunday:
            Console.WriteLine("Football!!");
            break;

        case DayOfWeek.Monday:
            Console.WriteLine("Another day, another dollar");
            break;

        case DayOfWeek.Tuesday:
            Console.WriteLine("At least it is not Monday");
            break;

        case DayOfWeek.Wednesday:
            Console.WriteLine("A fine day.");
            break;

        case DayOfWeek.Thursday:
            Console.WriteLine("Almost Friday...");
            break;

        case DayOfWeek.Friday:
            Console.WriteLine("Yes, Friday rules!");
            break;

        case DayOfWeek.Saturday:
            Console.WriteLine("Great day indeed.");
            break;
    }

    Console.WriteLine(); // Порожній рядок
}
*/

/*
static void ArrayOfObjects()
{
    Console.WriteLine("=> Array of Objects."); // Заголовок

    // Масив типу object може зберігати будь-які типи даних
    object[] myObjects = new object[4];

    myObjects[0] = 10; // int
    myObjects[1] = false; // bool
    myObjects[2] = new DateTime(1969, 3, 24); // дата
    myObjects[3] = "Form & Void"; // рядок

    // Перебір масиву
    foreach (object obj in myObjects)
    {
        // Вивід типу та значення кожного елемента
        Console.WriteLine("Type: {0}, Value: {1}", obj.GetType(), obj);
    }

    Console.WriteLine(); // Порожній рядок
}
*/
