public class Book
{
    public string Title { get; set; }
    public int Year { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }

    public Book(string title, int year, int totalCopies, int availableCopies)
    {
        Title = title;
        Year = year;
        TotalCopies = totalCopies;
        AvailableCopies = availableCopies;
    }

    public override string ToString()
    {
        return $"Название: {Title} | Год издания: {Year} | Всего экземпляров: {TotalCopies} | Доступно: {AvailableCopies}";
    }
}
