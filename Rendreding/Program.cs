public abstract class Document // создаем новый класс
{
    public string Author { get; set; }

    protected Document(string author) => Author = author;

    public abstract void Render();
}

public class TextDocument : Document // создаем новый класс
{
    public string Content { get; set; }

    public TextDocument(string author, string content) : base(author) => Content = content;

    public override void Render()
    {
        Console.WriteLine($"[Текст] Автор: {Author}\nСодержимое: {Content}");
    }
}

public class ImageDocument : Document // создаем новый класс
{
    public string Resolution { get; set; }

    public ImageDocument(string author, string resolution) : base(author) => Resolution = resolution;

    public override void Render()
    {
        Console.WriteLine($"[Изображение] Автор: {Author}\nРендеринг изображения с разрешением {Resolution}");
    }
}

class Program // создаем новый класс
{
    static void Main()// здесь мы добовляем метод
    {
        var documents = new List<Document>
        {
            new TextDocument("Лев Толстой", "Все счастливые семьи похожи друг на друга..."),
            new ImageDocument("Иван Шишкин", "3558x2180"),
            new TextDocument("Михаил Булгаков", "В белом плаще с кровавым подбоем...")
        };

        Console.WriteLine("----------------------- Рендеринг документов -----------------------\nНачинаю рендеринг...");
        foreach (Document document in documents)
        {
            Console.WriteLine("------------------------------------------------------------");
            document.Render();
        }
    }
}
