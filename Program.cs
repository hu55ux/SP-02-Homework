using ADO_.NET_Lesson_3;

LibraryContext database = new LibraryContext();

void Display()
{

    List<string> choices = new List<string> { "Get all authors", "Add author", "Edit author", "Exit" };
    ConsoleKeyInfo key;
    int choice = 0;
    bool isRunning = true;
    while (isRunning)
    {
        Console.Clear();
        Console.WriteLine("Use arrow keys to navigate and Enter to select.\n");
        for (int i = 0; i < choices.Count; i++)
        {
            if (i == choice)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine(choices[i]);
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine(choices[i]);
            }
        }
        key = Console.ReadKey();
        switch (key.Key)
        {
            case ConsoleKey.UpArrow:
                choice = (choice == 0) ? choices.Count - 1 : choice - 1;
                break;
            case ConsoleKey.DownArrow:
                choice = (choice == choices.Count - 1) ? 0 : choice + 1;
                break;
            case ConsoleKey.Enter:
                switch (choice)
                {
                    case 0:
                        var authors = GetAllAuthors();
                        Loading();
                        seeAllAuthors(authors);
                        break;
                    case 1:
                        Loading();
                        AddAuthor();
                        break;
                    case 2:
                        Loading();
                        EditAuthor();
                        break;
                    case 3:
                        isRunning = false;
                        break;
                    default:
                        break;
                }
                break;
        }
    }

}







List<Author> GetAllAuthors()
{
    return database.Authors.ToList();
}

void seeAllAuthors(List<Author> authors)
{
    for (int i = 0; i < authors.Count; i++)
    {
        Console.WriteLine($"{i + 1}.{authors[i]}.");
    }
    Console.WriteLine("Press Enter to continue!");
    Console.ReadKey();
}

void AddAuthor()
{
    Author author = new Author();

    Console.Write("Enter First Name: ");
    string? firstName = Console.ReadLine();
    if (string.IsNullOrEmpty(firstName))
    {
        Console.WriteLine("Name cannot be empty!!");
        return;
    }

    Console.Write("Enter Last Name: ");
    string? lastName = Console.ReadLine();
    if (string.IsNullOrEmpty(lastName))
    {
        Console.WriteLine("Name cannot be empty!!");
        return;
    }

    author.FirstName = firstName;
    author.LastName = lastName;

    database.Authors.Add(author);
    database.SaveChanges();

    Console.WriteLine("Author added! Press Enter to continue.");
    Console.ReadKey();
}

void EditAuthor()
{
    Console.Write("Enter the First Name of the author to edit: ");
    string? name = Console.ReadLine();
    if (string.IsNullOrEmpty(name))
    {
        Console.WriteLine("Name cannot be empty.");
        return;
    }

    var author = database.Authors.FirstOrDefault(n => n.FirstName == name);
    if (author == null)
    {
        Console.WriteLine($"Author with name {name} was not found.");
        Console.ReadKey();
        return;
    }

    Console.Write($"Enter author's new First Name (Current: {author.FirstName}): ");
    string? newFirstName = Console.ReadLine();
    if (!string.IsNullOrEmpty(newFirstName))
        author.FirstName = newFirstName;

    Console.Write($"Enter author's new Last Name (Current: {author.LastName}): ");
    string? newLastName = Console.ReadLine();
    if (!string.IsNullOrEmpty(newLastName))
        author.LastName = newLastName;

    database.SaveChanges();

    Console.WriteLine("Author updated! Press Enter to continue.");
    Console.ReadKey();
}

static void Loading()
{
    int total = 35; // progress bar uzunluğu
    for (int i = 0; i <= total; i++)
    {
        string bar = new string('█', i) + new string('-', total - i);
        Console.Write($"\r[{bar}] {i * 100 / total}%");
        Thread.Sleep(100); // sürəti tənzimləmək olar
    }
    Console.WriteLine();
}

Display();

