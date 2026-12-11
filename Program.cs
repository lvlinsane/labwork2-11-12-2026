using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static List<Book> books = new List<Book>();

    static void Main()
    {
        AddInitialBooks();

        bool running = true;

        while (running)
        {
            ShowMenu();
            Console.Write("Выберите действие: ");
            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    SortByTitle();
                    break;
                case "2":
                    SortByYear();
                    break;
                case "3":
                    ShowBooksAfterYear();
                    break;
                case "4":
                    ShowOldestAndNewest();
                    break;
                case "5":
                    ShowAvailableBooks();
                    break;
                case "6":
                    ShowTotalCopies();
                    break;
                case "0":
                    running = false;
                    Console.WriteLine("Программа завершена.");
                    break;
                default:
                    Console.WriteLine("Некорректный ввод. Выберите пункт от 0 до 6.");
                    break;
            }

            if (running)
            {
                Console.WriteLine("\nНажмите Enter, чтобы продолжить...");
                Console.ReadLine();
                Console.Clear();
            }
        }
    }

    static void AddInitialBooks()
    {
        books.Add(new Book("Мастер и Маргарита", 1967, 5, 3));
        books.Add(new Book("Преступление и наказание", 1866, 4, 2));
        books.Add(new Book("Война и мир", 1869, 6, 0));
        books.Add(new Book("Три товарища", 1936, 3, 1));
        books.Add(new Book("1984", 1949, 7, 5));
    }

    static void ShowMenu()
    {
        Console.WriteLine("========== СИСТЕМА УПРАВЛЕНИЯ БИБЛИОТЕКОЙ ==========");
        Console.WriteLine("1. Сортировать книги по названию");
        Console.WriteLine("2. Сортировать книги по году издания");
        Console.WriteLine("3. Показать книги, опубликованные после указанного года");
        Console.WriteLine("4. Найти самую старую и самую новую книгу");
        Console.WriteLine("5. Показать книги, доступные для выдачи");
        Console.WriteLine("6. Подсчитать общее количество экземпляров");
        Console.WriteLine("0. Выход");
    }

    static bool CheckCollection()
    {
        if (books.Count == 0)
        {
            Console.WriteLine("Коллекция книг пуста.");
            return false;
        }

        return true;
    }

    static void SortByTitle()
    {
        if (!CheckCollection())
            return;

        books.Sort((a, b) => string.Compare(a.Title, b.Title, StringComparison.CurrentCultureIgnoreCase));

        Console.WriteLine("\nКниги, отсортированные по названию:");
        PrintBooksWithFor();
    }

    static void SortByYear()
    {
        if (!CheckCollection())
            return;

        books.Sort((a, b) => a.Year.CompareTo(b.Year));

        Console.WriteLine("\nКниги, отсортированные по году издания:");
        PrintBooksWithForeach();
    }

    static void ShowBooksAfterYear()
    {
        if (!CheckCollection())
            return;

        int year;
        while (true)
        {
            Console.Write("Введите год: ");
            if (int.TryParse(Console.ReadLine(), out year) && year > 0)
                break;

            Console.WriteLine("Ошибка: введите корректный год.");
        }

        List<Book> result = books.FindAll(book => book.Year > year);

        if (result.Count == 0)
        {
            Console.WriteLine($"Книг, опубликованных после {year} года, не найдено.");
            return;
        }

        Console.WriteLine($"\nКниги, опубликованные после {year} года:");
        foreach (Book book in result)
        {
            Console.WriteLine(book);
        }
    }

    static void ShowOldestAndNewest()
    {
        if (!CheckCollection())
            return;

        Book oldest = books.OrderBy(book => book.Year).First();
        Book newest = books.OrderByDescending(book => book.Year).First();

        Console.WriteLine("\nСамая старая книга:");
        Console.WriteLine(oldest);

        Console.WriteLine("\nСамая новая книга:");
        Console.WriteLine(newest);
    }

    static void ShowAvailableBooks()
    {
        if (!CheckCollection())
            return;

        List<Book> availableBooks = books.FindAll(book => book.AvailableCopies > 0);

        if (availableBooks.Count == 0)
        {
            Console.WriteLine("Нет книг, доступных для выдачи.");
            return;
        }

        Console.WriteLine("\nКниги, доступные для выдачи:");
        foreach (Book book in availableBooks)
        {
            Console.WriteLine(book);
        }
    }

    static void ShowTotalCopies()
    {
        if (!CheckCollection())
            return;

        int total = 0;

        for (int i = 0; i < books.Count; i++)
        {
            total += books[i].TotalCopies;
        }

        Console.WriteLine($"Общее количество экземпляров книг в библиотеке: {total}");
    }

    static void PrintBooksWithFor()
    {
        for (int i = 0; i < books.Count; i++)
        {
            Console.WriteLine(books[i]);
        }
    }

    static void PrintBooksWithForeach()
    {
        foreach (Book book in books)
        {
            Console.WriteLine(book);
        }
    }
}
