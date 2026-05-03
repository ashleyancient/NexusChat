using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using NexusChat.Models;

namespace NexusChat.Services;

public sealed class MockDataService
{
    private static readonly Random Rng = new(20251205);

    public ObservableCollection<User> Users { get; } = new();
    public ObservableCollection<Chat> Chats { get; } = new();
    public ObservableCollection<Channel> Channels { get; } = new();
    public ObservableCollection<Story> Stories { get; } = new();
    public ObservableCollection<Notification> Notifications { get; } = new();
    public ObservableCollection<User> Contacts { get; } = new();

    public User CurrentUser { get; private set; } = new();

    public IReadOnlyList<(string Email, string Password)> KnownAccounts { get; } = new[]
    {
        ("admin@nexus.com", "password123"),
        ("user@nexus.com", "qwerty")
    };

    private static readonly (string First, string Last)[] NamePool =
    {
        ("Александр", "Петров"),
        ("Мария", "Иванова"),
        ("Дмитрий", "Соколов"),
        ("Анна", "Кузнецова"),
        ("Сергей", "Морозов"),
        ("Елена", "Новикова"),
        ("Никита", "Орлов"),
        ("Ольга", "Лебедева"),
        ("Кирилл", "Захаров"),
        ("Юлия", "Беляева"),
        ("Артём", "Ковалёв"),
        ("Наталья", "Васильева"),
        ("Максим", "Никитин"),
        ("Виктория", "Степанова"),
        ("Павел", "Сидоров"),
        ("Ксения", "Громова"),
        ("Иван", "Михайлов"),
        ("Дарья", "Жукова"),
        ("Майкл", "Андерсон"),
        ("Сара", "Уильямс"),
        ("Денис", "Романов"),
        ("Алина", "Ершова")
    };

    private static readonly string[] Bios =
    {
        "Designer, dreamer, doer.",
        "Кофе и код.",
        "Путешествую по миру.",
        "Работаю над собой.",
        "Pixel pusher",
        "Просто живу и радуюсь.",
        "Музыка — моя жизнь.",
        "Engineer at Nexus",
        "Книжный червь",
        "Бегаю по утрам.",
        "Photographer & creator",
        "Vibe curator",
        "Спорт. Семья. Свобода.",
        "На пути к мечте.",
        "Программирую людей.",
        "Кулинарный энтузиаст",
        "Исследователь космоса",
        "Минимализм и чай",
        "Дизайн меняет мир",
        "Building the future"
    };

    private static readonly (string Start, string End)[] GradientPool =
    {
        ("#7B61FF", "#00D4FF"),
        ("#FF6B6B", "#FFB86C"),
        ("#2ED573", "#1ABC9C"),
        ("#F368E0", "#FF4757"),
        ("#54A0FF", "#5F27CD"),
        ("#FFA502", "#FF7F50"),
        ("#00D2D3", "#0FBCF9"),
        ("#FFD93D", "#FFB142"),
        ("#A29BFE", "#6C5CE7"),
        ("#FD79A8", "#E84393"),
        ("#26DE81", "#20BF6B"),
        ("#45AAF2", "#2D98DA")
    };

    public MockDataService()
    {
        BuildUsers();
        BuildContacts();
        BuildChats();
        BuildChannels();
        BuildStories();
        BuildNotifications();
    }

    private void BuildUsers()
    {
        CurrentUser = new User
        {
            FirstName = "Алексей",
            LastName = "Морозов",
            Username = "alex_morozov",
            Email = "admin@nexus.com",
            Password = "password123",
            Bio = "Founder & engineer at Nexus.",
            PhoneNumber = "+7 (900) 123-45-67",
            AvatarColorStart = "#7B61FF",
            AvatarColorEnd = "#00D4FF",
            IsOnline = true,
            LastSeen = DateTime.Now
        };

        for (var i = 0; i < NamePool.Length; i++)
        {
            var (first, last) = NamePool[i];
            var grad = GradientPool[i % GradientPool.Length];
            var u = new User
            {
                FirstName = first,
                LastName = last,
                Username = Translit(first).ToLowerInvariant() + "_" + Translit(last).ToLowerInvariant(),
                Email = $"{Translit(first).ToLowerInvariant()}@nexus.com",
                Bio = Bios[i % Bios.Length],
                AvatarColorStart = grad.Start,
                AvatarColorEnd = grad.End,
                IsOnline = i % 3 == 0,
                LastSeen = DateTime.Now.AddMinutes(-Rng.Next(1, 60 * 24 * 5)),
                PhoneNumber = $"+7 (9{Rng.Next(10, 99)}) {Rng.Next(100, 999)}-{Rng.Next(10, 99)}-{Rng.Next(10, 99)}"
            };
            Users.Add(u);
        }
    }

    private void BuildContacts()
    {
        foreach (var u in Users)
        {
            Contacts.Add(u);
        }
    }

    private void BuildChats()
    {
        var saved = new Chat
        {
            Title = "Избранное",
            Subtitle = "Сохранённые сообщения",
            Kind = ChatKind.Saved,
            AvatarColorStart = "#FFD93D",
            AvatarColorEnd = "#FFA502",
            IsPinned = true
        };
        saved.Messages.Add(new Message
        {
            Sender = CurrentUser,
            IsOutgoing = true,
            Text = "Заметка: подготовить презентацию к понедельнику.",
            Timestamp = DateTime.Now.AddDays(-1).AddHours(-3),
            Status = MessageStatus.Read
        });
        saved.Messages.Add(new Message
        {
            Sender = CurrentUser,
            IsOutgoing = true,
            Text = "Идея для статьи — производительность WPF в .NET 8.",
            Timestamp = DateTime.Now.AddHours(-5),
            Status = MessageStatus.Read
        });
        Chats.Add(saved);

        for (var i = 0; i < 7; i++)
        {
            var u = Users[i];
            var chat = new Chat
            {
                Title = u.FullName,
                Subtitle = u.IsOnline ? "онлайн" : "не в сети",
                AvatarColorStart = u.AvatarColorStart,
                AvatarColorEnd = u.AvatarColorEnd,
                Kind = ChatKind.Direct,
                Counterpart = u,
                IsPinned = i == 0
            };
            FillDirectChat(chat, u);
            Chats.Add(chat);
        }

        var groupNames = new[]
        {
            ("Команда Nexus", "team_nexus", new[] { 1, 2, 3, 4, 7 }),
            ("Дизайн совет", "design_lab", new[] { 5, 6, 8, 9 }),
            ("Семья", "family", new[] { 10, 11, 12 }),
            ("Книжный клуб", "books_club", new[] { 13, 14, 15, 16, 17 })
        };
        foreach (var (title, _, indices) in groupNames)
        {
            var grad = GradientPool[Rng.Next(GradientPool.Length)];
            var chat = new Chat
            {
                Title = title,
                Subtitle = $"{indices.Length + 1} участника",
                AvatarColorStart = grad.Start,
                AvatarColorEnd = grad.End,
                Kind = ChatKind.Group
            };
            chat.Members.Add(CurrentUser);
            foreach (var idx in indices)
                if (idx < Users.Count) chat.Members.Add(Users[idx]);
            FillGroupChat(chat);
            Chats.Add(chat);
        }

        var bot = new Chat
        {
            Title = "Nexus Assistant",
            Subtitle = "бот",
            Kind = ChatKind.Bot,
            AvatarColorStart = "#00D4FF",
            AvatarColorEnd = "#7B61FF"
        };
        bot.Messages.Add(new Message { Text = "Здравствуйте! Я помогу разобраться в Nexus. Введите /help.", Timestamp = DateTime.Now.AddDays(-2) });
        bot.Messages.Add(new Message { IsOutgoing = true, Sender = CurrentUser, Text = "/help", Timestamp = DateTime.Now.AddDays(-2).AddMinutes(1), Status = MessageStatus.Read });
        bot.Messages.Add(new Message { Text = "Доступные команды: /chats, /channels, /settings.", Timestamp = DateTime.Now.AddDays(-2).AddMinutes(2) });
        Chats.Add(bot);

        var channelTitles = new[]
        {
            ("Tech News", "#54A0FF", "#5F27CD"),
            ("Crypto Today", "#FFA502", "#FF7F50"),
            ("Nexus Science", "#00D2D3", "#0FBCF9")
        };
        foreach (var (title, start, end) in channelTitles)
        {
            var chat = new Chat
            {
                Title = title,
                Subtitle = "канал",
                Kind = ChatKind.Channel,
                AvatarColorStart = start,
                AvatarColorEnd = end
            };
            FillChannelChat(chat);
            Chats.Add(chat);
        }
    }

    private void FillDirectChat(Chat chat, User other)
    {
        var phrases = new[]
        {
            "Привет! Как дела?",
            "Видел новый пресет? Просто огонь.",
            "Давай созвонимся завтра в 11:00.",
            "Скинул тебе документ, посмотри пожалуйста.",
            "Спасибо за помощь!",
            "Я в дороге, буду через час.",
            "Что планируешь на выходных?",
            "Прочитал статью — очень интересно.",
            "Сегодня без меня, дела навалились.",
            "Обновил макеты, посмотри как будет время.",
            "Посмотри пожалуйста pull request.",
            "Идея для нового продукта — обсудим?",
            "Я заберу всё на себя, не переживай.",
            "Будь добр, перешли координаты.",
            "Запиши ссылку, чтобы не потерялась."
        };

        var count = Rng.Next(20, 40);
        var t = DateTime.Now.AddDays(-2);
        for (var i = 0; i < count; i++)
        {
            var outgoing = i % 2 == 0;
            var msg = new Message
            {
                Sender = outgoing ? CurrentUser : other,
                IsOutgoing = outgoing,
                Text = phrases[Rng.Next(phrases.Length)],
                Timestamp = t.AddMinutes(Rng.Next(5, 90)),
                Status = outgoing ? (MessageStatus)Rng.Next(1, 4) : MessageStatus.Read
            };
            t = msg.Timestamp;
            chat.Messages.Add(msg);
        }

        if (Rng.NextDouble() > 0.5)
        {
            chat.Messages.Add(new Message
            {
                Sender = other,
                Type = MessageType.File,
                AttachmentName = "Презентация_Q4.pdf",
                AttachmentSize = "2.4 МБ",
                Text = string.Empty,
                Timestamp = t.AddMinutes(5),
                Status = MessageStatus.Read
            });
        }

        if (Rng.NextDouble() > 0.4)
        {
            chat.Messages.Add(new Message
            {
                Sender = other,
                Type = MessageType.Voice,
                VoiceDurationSeconds = Rng.Next(5, 60),
                Timestamp = t.AddMinutes(8),
                Status = MessageStatus.Read
            });
        }

        chat.UnreadCount = Rng.Next(0, 4);
    }

    private void FillGroupChat(Chat chat)
    {
        var phrases = new[]
        {
            "Всем привет!",
            "Кто на встрече сегодня?",
            "Подготовил отчёт, прикладываю.",
            "Хорошая мысль, поддерживаю.",
            "Давайте перенесём на четверг.",
            "Я закончил свою часть, жду ревью.",
            "Кстати, классные новости из дизайна.",
            "Не забудьте про дедлайн в пятницу.",
            "Кто возьмёт на себя задачу #345?",
            "Сделаем это лучшим обновлением.",
            "Поздравляю всех с релизом!",
            "Согласен, нужен апдейт документации."
        };
        var count = Rng.Next(25, 50);
        var t = DateTime.Now.AddDays(-3);
        for (var i = 0; i < count; i++)
        {
            var sender = chat.Members[Rng.Next(chat.Members.Count)];
            var outgoing = sender == CurrentUser;
            chat.Messages.Add(new Message
            {
                Sender = sender,
                IsOutgoing = outgoing,
                Text = phrases[Rng.Next(phrases.Length)],
                Timestamp = t.AddMinutes(Rng.Next(15, 90)),
                Status = outgoing ? MessageStatus.Read : MessageStatus.Read
            });
            t = chat.Messages[^1].Timestamp;
        }

        chat.Messages.Insert(Math.Min(chat.Messages.Count, 10), new Message
        {
            Type = MessageType.System,
            Text = $"{chat.Members[Rng.Next(1, chat.Members.Count)].FirstName} добавлен(а) в группу",
            Timestamp = chat.Messages[Math.Min(chat.Messages.Count - 1, 9)].Timestamp.AddSeconds(1)
        });
        chat.UnreadCount = Rng.Next(0, 6);
    }

    private void FillChannelChat(Chat chat)
    {
        var posts = new[]
        {
            "Microsoft анонсировала .NET 9 с улучшениями производительности и AOT.",
            "WPF продолжает развиваться — новые улучшения рендеринга в .NET 8.",
            "Nexus Chat готовится к выходу на новые рынки.",
            "Подборка лучших инструментов для дизайнеров в 2025 году.",
            "Как мы оптимизировали загрузку приложения на 40%.",
            "Большое обновление платформы — стабильность и скорость.",
            "Опубликован новый гайд по кастомным контролам в WPF."
        };
        var t = DateTime.Now.AddDays(-5);
        foreach (var p in posts)
        {
            chat.Messages.Add(new Message
            {
                Text = p,
                Timestamp = t,
                Status = MessageStatus.Read
            });
            t = t.AddHours(Rng.Next(4, 18));
        }
        chat.UnreadCount = Rng.Next(0, 12);
    }

    private void BuildChannels()
    {
        var data = new (string Name, string Username, string Description, long Subs, string Cat, string Start, string End)[]
        {
            ("Tech News", "@technews", "Новости технологий, которые меняют мир: ИИ, гаджеты, веб и облако.", 1_200_000, "Tech", "#54A0FF", "#5F27CD"),
            ("Crypto Today", "@crypto_today", "Анализ криптовалют, разборы рынка и обзоры проектов каждый день.", 890_000, "Финансы", "#FFA502", "#FF7F50"),
            ("Nexus Science", "@science_hub", "Открытия, исследования и научно-популярные истории.", 2_100_000, "Наука", "#00D2D3", "#0FBCF9"),
            ("Ежедневные мемы", "@memes_daily", "Подборка лучших шуток и мемов рунета каждое утро.", 5_400_000, "Юмор", "#F368E0", "#FF4757"),
            ("Finance Pro", "@financepro", "Инвестиции, личные финансы и аналитика рынка от профессионалов.", 340_000, "Финансы", "#26DE81", "#20BF6B"),
            ("GameZone", "@gamezone", "Гайды, обзоры и трейлеры новых игр.", 1_700_000, "Игры", "#A29BFE", "#6C5CE7"),
            ("Музыкальная атмосфера", "@musicvibes", "Плейлисты, премьеры и культовые альбомы недели.", 980_000, "Музыка", "#FD79A8", "#E84393"),
            ("Sports Live", "@sportslive", "Прямые трансляции, статистика и аналитика мирового спорта.", 3_200_000, "Спорт", "#45AAF2", "#2D98DA")
        };
        foreach (var d in data)
        {
            Channels.Add(new Channel
            {
                Name = d.Name,
                Username = d.Username,
                Description = d.Description,
                SubscriberCount = d.Subs,
                Category = d.Cat,
                AvatarColorStart = d.Start,
                AvatarColorEnd = d.End,
                IsSubscribed = Rng.NextDouble() > 0.6
            });
        }
    }

    private void BuildStories()
    {
        for (var i = 0; i < Math.Min(10, Users.Count); i++)
        {
            var u = Users[i];
            Stories.Add(new Story
            {
                Author = u,
                PublishedAt = DateTime.Now.AddHours(-Rng.Next(1, 18)),
                GradientStart = u.AvatarColorStart,
                GradientEnd = u.AvatarColorEnd,
                Caption = "Моменты дня",
                IsViewed = Rng.NextDouble() > 0.6
            });
        }
    }

    private void BuildNotifications()
    {
        for (var i = 0; i < 10 && i < Chats.Count; i++)
        {
            var c = Chats[i];
            Notifications.Add(new Notification
            {
                Kind = NotificationKind.NewMessage,
                Title = c.Title,
                Preview = c.LastPreview,
                Timestamp = DateTime.Now.AddMinutes(-Rng.Next(1, 60 * 24 * 3)),
                RelatedChat = c,
                IsRead = i >= 4
            });
        }
        if (Users.Count > 0)
        {
            Notifications.Add(new Notification
            {
                Kind = NotificationKind.ContactRequest,
                Title = Users[0].FullName,
                Preview = "Хочет добавить вас в контакты",
                Timestamp = DateTime.Now.AddMinutes(-15),
                IsRead = false
            });
        }
    }

    private static string Translit(string s)
    {
        var map = new Dictionary<char, string>
        {
            ['а'] = "a", ['б'] = "b", ['в'] = "v", ['г'] = "g", ['д'] = "d", ['е'] = "e", ['ё'] = "e",
            ['ж'] = "zh", ['з'] = "z", ['и'] = "i", ['й'] = "y", ['к'] = "k", ['л'] = "l", ['м'] = "m",
            ['н'] = "n", ['о'] = "o", ['п'] = "p", ['р'] = "r", ['с'] = "s", ['т'] = "t", ['у'] = "u",
            ['ф'] = "f", ['х'] = "h", ['ц'] = "c", ['ч'] = "ch", ['ш'] = "sh", ['щ'] = "sh",
            ['ъ'] = "", ['ы'] = "y", ['ь'] = "", ['э'] = "e", ['ю'] = "yu", ['я'] = "ya"
        };
        var lower = s.ToLowerInvariant();
        var result = new System.Text.StringBuilder();
        foreach (var ch in lower)
        {
            if (map.TryGetValue(ch, out var t)) result.Append(t);
            else if (ch >= 'a' && ch <= 'z') result.Append(ch);
            else if (ch >= '0' && ch <= '9') result.Append(ch);
        }
        return result.ToString();
    }
}
