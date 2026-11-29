using Microsoft.EntityFrameworkCore;

namespace dz;

public class LibraryDbContext : DbContext
{
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=library.db");
    }

    public async Task InitializeDatabaseAsync()
    {
        await Database.EnsureCreatedAsync();

        if (await Authors.AnyAsync())
        {
            return;
        }

        var authors = new List<Author>
        {
            new Author { FirstName = "Тарас", LastName = "Шевченко", Country = "Україна", BirthYear = 1814 },
            new Author { FirstName = "Іван", LastName = "Франко", Country = "Україна", BirthYear = 1856 },
            new Author { FirstName = "Леся", LastName = "Українка", Country = "Україна", BirthYear = 1871 },
            new Author { FirstName = "Михайло", LastName = "Коцюбинський", Country = "Україна", BirthYear = 1864 },
            new Author { FirstName = "Василь", LastName = "Стус", Country = "Україна", BirthYear = 1938 },
            new Author { FirstName = "Джордж", LastName = "Орвелл", Country = "Велика Британія", BirthYear = 1903 },
            new Author { FirstName = "Артур Конан", LastName = "Дойл", Country = "Велика Британія", BirthYear = 1859 },
            new Author { FirstName = "Агата", LastName = "Крісті", Country = "Велика Британія", BirthYear = 1890 },
            new Author { FirstName = "Стівен", LastName = "Кінг", Country = "США", BirthYear = 1947 },
            new Author { FirstName = "Дж. К.", LastName = "Роулінг", Country = "Велика Британія", BirthYear = 1965 },
            new Author { FirstName = "Дж. Р. Р.", LastName = "Толкін", Country = "Велика Британія", BirthYear = 1892 },
            new Author { FirstName = "Франц", LastName = "Кафка", Country = "Австрія", BirthYear = 1883 },
            new Author { FirstName = "Ернест", LastName = "Гемінґвей", Country = "США", BirthYear = 1899 },
            new Author { FirstName = "Габріель", LastName = "Гарсія Маркес", Country = "Колумбія", BirthYear = 1927 },
            new Author { FirstName = "Айзек", LastName = "Азімов", Country = "США", BirthYear = 1920 }
        };

        await Authors.AddRangeAsync(authors);
        await SaveChangesAsync();

        var books = new List<Book>
        {
            new Book { Title = "Кобзар", Year = 1840, Genre = "Поезія", Pages = 280, Description = "Збірка поетичних творів", AuthorId = authors[0].Id },
            new Book { Title = "Гайдамаки", Year = 1841, Genre = "Поема", Pages = 150, Description = "Історична поема про повстання", AuthorId = authors[0].Id },
            new Book { Title = "Катерина", Year = 1838, Genre = "Поема", Pages = 64, Description = "Трагічна поема про долю дівчини", AuthorId = authors[0].Id },
            new Book { Title = "Кавказ", Year = 1845, Genre = "Поема", Pages = 45, Description = "Поема-викриття колоніалізму", AuthorId = authors[0].Id },
            new Book { Title = "Сон", Year = 1844, Genre = "Сатира", Pages = 52, Description = "Сатирична поема", AuthorId = authors[0].Id },
            new Book { Title = "І мертвим, і живим", Year = 1845, Genre = "Послання", Pages = 40, Description = "Послання землякам", AuthorId = authors[0].Id },

            new Book { Title = "Захар Беркут", Year = 1883, Genre = "Історична повість", Pages = 240, Description = "Повість про боротьбу проти монголів", AuthorId = authors[1].Id },
            new Book { Title = "Украдене щастя", Year = 1893, Genre = "Драма", Pages = 120, Description = "Класична психологічна драма", AuthorId = authors[1].Id },
            new Book { Title = "Мойсей", Year = 1905, Genre = "Філософська поема", Pages = 90, Description = "Поема про проводиря народу", AuthorId = authors[1].Id },
            new Book { Title = "Борислав сміється", Year = 1881, Genre = "Роман", Pages = 310, Description = "Роман про робітничий рух", AuthorId = authors[1].Id },
            new Book { Title = "Зів'яле листя", Year = 1896, Genre = "Лірика", Pages = 110, Description = "Лірична драма про кохання", AuthorId = authors[1].Id },
            new Book { Title = "Лис Микита", Year = 1890, Genre = "Казка", Pages = 160, Description = "Сатирична казка для дітей та дорослих", AuthorId = authors[1].Id },

            new Book { Title = "Лісова пісня", Year = 1911, Genre = "Драма-феєрія", Pages = 140, Description = "Фольклорна драма-феєрія", AuthorId = authors[2].Id },
            new Book { Title = "Бояриня", Year = 1910, Genre = "Драматична поема", Pages = 85, Description = "Історична драматична поема", AuthorId = authors[2].Id },
            new Book { Title = "Кассандра", Year = 1907, Genre = "Драматична поема", Pages = 130, Description = "Антична трагедія пророчиці", AuthorId = authors[2].Id },
            new Book { Title = "Камінний господар", Year = 1912, Genre = "Драма", Pages = 115, Description = "Психологічна драма про Дон Жуана", AuthorId = authors[2].Id },
            new Book { Title = "Contra spem spero", Year = 1890, Genre = "Поезія", Pages = 30, Description = "Життєствердна поетична збірка", AuthorId = authors[2].Id },

            new Book { Title = "Тіні забутих предків", Year = 1911, Genre = "Повість", Pages = 160, Description = "Повість про гуцульських Ромео і Джульєтту", AuthorId = authors[3].Id },
            new Book { Title = "Intermezzo", Year = 1908, Genre = "Новела", Pages = 35, Description = "Психологічна імпресіоністична новела", AuthorId = authors[3].Id },
            new Book { Title = "Fata morgana", Year = 1910, Genre = "Повість", Pages = 190, Description = "Повість про події 1905 року", AuthorId = authors[3].Id },
            new Book { Title = "Дорогою ціною", Year = 1901, Genre = "Пригодницька повість", Pages = 95, Description = "Повість про втечу від кріпацтва", AuthorId = authors[3].Id },
            new Book { Title = "Коні не винні", Year = 1912, Genre = "Новела", Pages = 40, Description = "Сатирична новела", AuthorId = authors[3].Id },

            new Book { Title = "Палімпсести", Year = 1986, Genre = "Поезія", Pages = 220, Description = "Поетична збірка дисидентського періоду", AuthorId = authors[4].Id },
            new Book { Title = "Круговерть", Year = 1965, Genre = "Поезія", Pages = 130, Description = "Перша збірка поезій", AuthorId = authors[4].Id },
            new Book { Title = "Зимові дерева", Year = 1970, Genre = "Поезія", Pages = 145, Description = "Самвидавна збірка", AuthorId = authors[4].Id },
            new Book { Title = "Веселий цвинтар", Year = 1971, Genre = "Поезія", Pages = 100, Description = "Саркастична поезія", AuthorId = authors[4].Id },

            new Book { Title = "1984", Year = 1949, Genre = "Антиутопія", Pages = 328, Description = "Культовий роман про тоталітаризм", AuthorId = authors[5].Id },
            new Book { Title = "Колгосп тварин", Year = 1945, Genre = "Сатирична алегорія", Pages = 112, Description = "Алегорична повість про революцію", AuthorId = authors[5].Id },
            new Book { Title = "Данина Каталонії", Year = 1938, Genre = "Мемуари", Pages = 260, Description = "Спогади про Громадянську війну в Іспанії", AuthorId = authors[5].Id },
            new Book { Title = "У злиднях Парижа і Лондона", Year = 1933, Genre = "Автобіографія", Pages = 230, Description = "Автобіографічна повість", AuthorId = authors[5].Id },
            new Book { Title = "Нехай квітне аспідистра", Year = 1936, Genre = "Роман", Pages = 250, Description = "Роман про бунт проти грошового культу", AuthorId = authors[5].Id },

            new Book { Title = "Етюд у багряних тонах", Year = 1887, Genre = "Детектив", Pages = 180, Description = "Перша поява Шерлока Холмса", AuthorId = authors[6].Id },
            new Book { Title = "Знак чотирьох", Year = 1890, Genre = "Детектив", Pages = 200, Description = "Другий роман про пригоди Холмса", AuthorId = authors[6].Id },
            new Book { Title = "Собака Баскервілів", Year = 1902, Genre = "Детектив", Pages = 256, Description = "Містична таємниця на болотах Девонширу", AuthorId = authors[6].Id },
            new Book { Title = "Долина страху", Year = 1915, Genre = "Детектив", Pages = 240, Description = "Останній роман про Шерлока Холмса", AuthorId = authors[6].Id },
            new Book { Title = "Загублений світ", Year = 1912, Genre = "Фантастика", Pages = 310, Description = "Експедиція до динозаврів професора Челленджера", AuthorId = authors[6].Id },

            new Book { Title = "Вбивство у Східному експресі", Year = 1934, Genre = "Детектив", Pages = 256, Description = "Справа Еркюля Пуаро у засніженому потязі", AuthorId = authors[7].Id },
            new Book { Title = "І не лишилось жодного", Year = 1939, Genre = "Детектив", Pages = 272, Description = "Десять незнайомців на безлюдному острові", AuthorId = authors[7].Id },
            new Book { Title = "Смерть на Нілі", Year = 1937, Genre = "Детектив", Pages = 288, Description = "Розслідування вбивства під час круїзу", AuthorId = authors[7].Id },
            new Book { Title = "Вбивство Роджера Екройда", Year = 1926, Genre = "Детектив", Pages = 312, Description = "Детектив з несподіваною розв'язкою", AuthorId = authors[7].Id },
            new Book { Title = "Тіло в бібліотеці", Year = 1942, Genre = "Детектив", Pages = 224, Description = "Справа міс Марпл", AuthorId = authors[7].Id },

            new Book { Title = "Сяйво", Year = 1977, Genre = "Жахи", Pages = 447, Description = "Жахи в ізольованому готелі Оверлук", AuthorId = authors[8].Id },
            new Book { Title = "Воно", Year = 1986, Genre = "Жахи", Pages = 1138, Description = "Древнє зло у містечку Деррі", AuthorId = authors[8].Id },
            new Book { Title = "Зелена миля", Year = 1996, Genre = "Драма", Pages = 432, Description = "Історія тюремного блоку смертників", AuthorId = authors[8].Id },
            new Book { Title = "Мизері", Year = 1987, Genre = "Психологічний трилер", Pages = 320, Description = "Письменник у полоні одержимої фанатки", AuthorId = authors[8].Id },
            new Book { Title = "11/22/63", Year = 2011, Genre = "Фантастика", Pages = 849, Description = "Подорож у часі задля порятунку Кеннеді", AuthorId = authors[8].Id },
            new Book { Title = "Темна вежа: Стрілець", Year = 1982, Genre = "Темне фентезі", Pages = 224, Description = "Початок великої епопеї Роланда", AuthorId = authors[8].Id },

            new Book { Title = "Гаррі Поттер і філософський камінь", Year = 1997, Genre = "Фентезі", Pages = 309, Description = "Перший рік навчання у Гоґвортсі", AuthorId = authors[9].Id },
            new Book { Title = "Гаррі Поттер і таємна кімната", Year = 1998, Genre = "Фентезі", Pages = 341, Description = "Таємничі напади на учнів Гоґвортсу", AuthorId = authors[9].Id },
            new Book { Title = "Гаррі Поттер і в'язень Азкабану", Year = 1999, Genre = "Фентезі", Pages = 435, Description = "Втеча Сіріуса Блека", AuthorId = authors[9].Id },
            new Book { Title = "Гаррі Поттер і келих вогню", Year = 2000, Genre = "Фентезі", Pages = 636, Description = "Турнір Трьох Чарівників", AuthorId = authors[9].Id },
            new Book { Title = "Гаррі Поттер і Орден Фенікса", Year = 2003, Genre = "Фентезі", Pages = 766, Description = "Повернення Темного Лорда", AuthorId = authors[9].Id },

            new Book { Title = "Гобіт, або Туди і звідти", Year = 1937, Genre = "Фентезі", Pages = 310, Description = "Подорож Більбо Беггінса до Самотньої Гори", AuthorId = authors[10].Id },
            new Book { Title = "Братство Персня", Year = 1954, Genre = "Епічне фентезі", Pages = 423, Description = "Початок подорожі до Мордору", AuthorId = authors[10].Id },
            new Book { Title = "Дві вежі", Year = 1954, Genre = "Епічне фентезі", Pages = 352, Description = "Друга частина Володаря Перснів", AuthorId = authors[10].Id },
            new Book { Title = "Повернення короля", Year = 1955, Genre = "Епічне фентезі", Pages = 416, Description = "Вирішальна битва за Середзем'я", AuthorId = authors[10].Id },
            new Book { Title = "Сильмариліон", Year = 1977, Genre = "Міфологія", Pages = 365, Description = "Міфи та легенди прадавніх епох", AuthorId = authors[10].Id },

            new Book { Title = "Перевтілення", Year = 1915, Genre = "Екзистенціалізм", Pages = 80, Description = "Історія Грегора Замзи", AuthorId = authors[11].Id },
            new Book { Title = "Процес", Year = 1925, Genre = "Роман", Pages = 250, Description = "Судовий процес Йозефа К.", AuthorId = authors[11].Id },
            new Book { Title = "Замок", Year = 1926, Genre = "Роман", Pages = 350, Description = "Спроби землеміра потрапити до Замку", AuthorId = authors[11].Id },
            new Book { Title = "Америка", Year = 1927, Genre = "Роман", Pages = 290, Description = "Пригоди юного емігранта", AuthorId = authors[11].Id },

            new Book { Title = "Старий і море", Year = 1952, Genre = "Повість", Pages = 128, Description = "Боротьба кубинського рибалки з велетенською рибою", AuthorId = authors[12].Id },
            new Book { Title = "Прощавай, зброє!", Year = 1929, Genre = "Роман", Pages = 332, Description = "Кохання на фоні Першої світової війни", AuthorId = authors[12].Id },
            new Book { Title = "По кому подзвін", Year = 1940, Genre = "Військовий роман", Pages = 471, Description = "Партизанська війна в Іспанії", AuthorId = authors[12].Id },
            new Book { Title = "Свято, яке завжди з тобою", Year = 1964, Genre = "Мемуари", Pages = 220, Description = "Спогади про Париж двадцятих років", AuthorId = authors[12].Id },

            new Book { Title = "Сто років самотності", Year = 1967, Genre = "Магічний реалізм", Pages = 417, Description = "Хроніка семи поколінь родини Буендіа", AuthorId = authors[13].Id },
            new Book { Title = "Кохання під час холери", Year = 1985, Genre = "Роман", Pages = 348, Description = "Історія вірного піввікового кохання", AuthorId = authors[13].Id },
            new Book { Title = "Осінь патріарха", Year = 1975, Genre = "Роман", Pages = 270, Description = "Роман про владу диктатора", AuthorId = authors[13].Id },
            new Book { Title = "Хроніка вбивства, про яке знали заздалегідь", Year = 1981, Genre = "Детектив", Pages = 120, Description = "Психологічна повість-реконструкція", AuthorId = authors[13].Id },

            new Book { Title = "Я, робот", Year = 1950, Genre = "Наукова фантастика", Pages = 253, Description = "Три закони робототехніки", AuthorId = authors[14].Id },
            new Book { Title = "Фундація", Year = 1951, Genre = "Космічна опера", Pages = 255, Description = "Падіння Галактичної Імперії та психоісторія", AuthorId = authors[14].Id },
            new Book { Title = "Фундація та Імперія", Year = 1952, Genre = "Космічна опера", Pages = 247, Description = "Поява могутнього мутанта Мула", AuthorId = authors[14].Id },
            new Book { Title = "Друга Фундація", Year = 1953, Genre = "Космічна опера", Pages = 210, Description = "Пошуки прихованого осередку психоісториків", AuthorId = authors[14].Id },
            new Book { Title = "Сталеві печери", Year = 1954, Genre = "Фантастичний детектив", Pages = 224, Description = "Розслідування вбивства детективом Бейлі та роботом Деніелом", AuthorId = authors[14].Id }
        };

        await Books.AddRangeAsync(books);
        await SaveChangesAsync();
    }
}
