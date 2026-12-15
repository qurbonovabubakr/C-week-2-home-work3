//1
//public class Rectangle
// {
//     public int Width { get; set; }
//     public int Height { get; set; }
//     public string Color { get; set; } = string.Empty;

//     public Rectangle() { }

//     public Rectangle(int width, int height, string color)
//     {
//         Width = width;
//         Height = height;
//         Color = color;
//     }

//     public int GetArea() => Width * Height;

//     public int GetPerimeter() => 2 * (Width + Height);
// }



// 2)
// public class User
// {
//     public string FirstName { get; set; } = string.Empty;
//     public string LastName { get; set; } = string.Empty;
//     public string Username { get; set; } = string.Empty;
//     public string PasswordHash { get; set; } = string.Empty;
//     public bool IsLoggedIn { get; set; }
//     public DateTime CreatedAt { get; set; }

//     public User() { }

//     public User(string firstName, string lastName, string username, string password)
//     {
//         FirstName = firstName;
//         LastName = lastName;
//         Username = username;
//         PasswordHash = Hash(password);
//         CreatedAt = DateTime.Now;
//     }

//     private string Hash(string password) => $"hash_{password}";

//     public void Login(string username, string password)
//     {
//         if (Username == username && PasswordHash == Hash(password))
//         {
//             IsLoggedIn = true;
//             Console.WriteLine($"Добро пожаловать, {FirstName}!");
//         }
//         else
//         {
//             Console.WriteLine("Ошибка входа: проверьте логин или пароль.");
//         }
//     }

//     public void Logout()
//     {
//         IsLoggedIn = false;
//         Console.WriteLine("Вы вышли из системы.");
//     }

//     public string GetFullInfo() => $"{FirstName} {LastName} | Логин: {Username} | Онлайн: {IsLoggedIn}";

//     public void ChangePassword(string oldPassword, string newPassword)
//     {
//         if (PasswordHash == Hash(oldPassword))
//         {
//             PasswordHash = Hash(newPassword);
//         }
//     }

//     public int GetAccountAgeInDays() => (DateTime.Now - CreatedAt).Days;
// }



// 3)
// public class Book
// {
//     private string title;
//     private string genre;
//     private int pages;

//     public Book(string title, string genre, int pages)
//     {
//         this.title = title;
//         this.genre = genre;
//         this.pages = pages;
//     }

//     public string GetInfo() => $"Книга: {title}, Жанр: {genre}, Страниц: {pages}";
// }

// public class Author
// {
//     private string name;
//     private int age;
//     private string nationality;
//     private List<Book> books = new();

//     public Author()
//     {
//         name = "Unknown";
//         age = 0;
//         nationality = "Unknown";
//     }

//     public Author(string name, int age)
//     {
//         this.name = name;
//         this.age = age;
//         nationality = "Unknown";
//     }

//     public Author(string name, int age, string nationality)
//     {
//         this.name = name;
//         this.age = age;
//         this.nationality = nationality;
//     }

//     public string GetName() => name;

//     public int GetAge() => age;

//     public string GetNationality() => nationality;

//     public void Introduce() => Console.WriteLine($"Меня зовут {name}. Мне {age} лет. Я из {nationality}.");

//     public void CelebrateBirthday() => age++;

//     public void AddBook(Book book) => books.Add(book);

//     public List<Book> ListBooks() => books;
// }



// 4
// public class Country
// {
//     private string name;
//     private string capital;
//     private int population;
//     private string officialLanguage;

//     public Country(string name, string capital, int population, string officialLanguage)
//     {
//         this.name = name;
//         this.capital = capital;
//         this.population = population;
//         this.officialLanguage = officialLanguage;
//     }

//     public string GetName() => name;

//     public void SetCapital(string capital) => this.capital = capital;

//     public string GetCapital() => capital;

//     public void SetPopulation(int population) => this.population = population;

//     public int GetPopulation() => population;

//     public void SetOfficialLanguage(string language) => officialLanguage = language;

//     public string GetOfficialLanguage() => officialLanguage;
// }



// 5)
// public class Rectangle
// {
//     public int Width { get; set; }
//     public int Height { get; set; }
//     public string Color { get; set; } = string.Empty;

//     public int GetArea() => Width * Height;

//     public int GetPerimeter() => 2 * (Width + Height);
// }



// 6)
// public class User
// {
//     public string FirstName { get; set; } = string.Empty;
//     public string LastName { get; set; } = string.Empty;
//     public string Username { get; set; } = string.Empty;
//     public string Password { get; set; } = string.Empty;
//     public bool IsLoggedIn { get; set; }

//     public void Login(string username, string password)
//     {
//         if (Username == username && Password == password)
//         {
//             IsLoggedIn = true;
//             Console.WriteLine("User logged in successfully");
//         }
//         else
//         {
//             Console.WriteLine("Your password or username is incorrect");
//         }
//     }

//     public void Logout() => IsLoggedIn = false;

//     public string GetFullInfo() => $"{FirstName} {LastName} - {IsLoggedIn}";
// }



// 7)
// public class Country
// {
//     private string name;
//     private string capital;
//     private int population;
//     private string officialLanguage;

//     public Country(string name, string capital, int population, string officialLanguage)
//     {
//         this.name = name;
//         this.capital = capital;
//         this.population = population;
//         this.officialLanguage = officialLanguage;
//     }

//     public string GetName() => name;

//     public void SetCapital(string capital) => this.capital = capital;

//     public string GetCapital() => capital;

//     public void SetPopulation(int population) => this.population = population;

//     public int GetPopulation() => population;

//     public void SetOfficialLanguage(string language) => officialLanguage = language;

//     public string GetOfficialLanguage() => officialLanguage;
// }