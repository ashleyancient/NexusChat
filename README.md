# NexusChat

> **Connect beyond limits** — современный мессенджер на WPF (.NET 8) с MVVM-архитектурой, тёмной темой и богатым UI.

NexusChat — это однопроектное WPF-приложение, вдохновлённое Telegram. Поддерживает чаты, группы, каналы, истории, настройки, кастомное оформление окна и темы. Все данные генерируются моковым сервисом, без сторонних NuGet-пакетов.

## Стек

- **.NET 8** + **WPF** (`net8.0-windows`)
- **C# 12**, MVVM (без MVVM-фреймворков)
- Только стандартные WPF-пакеты — ни одного внешнего NuGet
- Стили в `App.xaml` (ResourceDictionary, разбит на 5 файлов)
- `ObservableCollection<T>`, `INotifyPropertyChanged`, кастомный `RelayCommand`

## Запуск

```powershell
dotnet build NexusChat.sln
dotnet run --project NexusChat\NexusChat.csproj
```

> Запуск возможен только на Windows (WPF). Сборку можно делать и на Linux/macOS благодаря `<EnableWindowsTargeting>true</EnableWindowsTargeting>`.

## Демо-аккаунты

| Email                | Пароль        |
| -------------------- | ------------- |
| `admin@nexus.com`    | `password123` |
| `user@nexus.com`     | `qwerty`      |

## Структура

```
NexusChat/
├── App.xaml / App.xaml.cs           — точка входа, темы, навигация между окнами
├── NexusChat.csproj                 — единый проект
├── Commands/                        — RelayCommand, RelayCommand<T>
├── Converters/                      — Bool→Visibility, TimeAgo, OnlineStatus, Hex→Brush, ...
├── Models/                          — User, Chat, Message, Channel, Story, Notification
├── Services/                        — MockData, Theme, Navigation, Notification
├── Styles/                          — Colors, Buttons, Inputs, Lists, Misc
├── ViewModels/                      — Base, Auth, Main, Chat, Contacts, Profile, Settings
└── Views/
    ├── AuthWindow                   — экран авторизации/регистрации
    ├── MainWindow                   — главное окно с кастомным титулбаром
    ├── Pages/                       — ChatsPage, ContactsPage, StoriesPage, ChannelsPage,
    │                                  SettingsPage, NotificationsPage
    └── Controls/                    — AvatarControl, ChatListItem, MessageBubble,
                                       StoryCircle, EmojiPicker
```

## Возможности

- Кастомный `WindowChrome`: borderless window, кнопки свернуть/развернуть/закрыть, drag за заголовок
- Тёмная тема по умолчанию + переключатель на светлую через `ThemeService`
- 6 акцентных цветов на выбор
- Список чатов: поиск, фильтры (Все / Непрочитанные / Группы / Каналы), закрепление, mute, удаление, контекстные меню
- Чат-детали: 6 типов сообщений (текст, изображение, файл, голосовое, стикер, системное), цитирование, реакции, статусы доставки (✓ ✓✓ ✓✓ синие)
- Анимации: fade-in страниц, slide+fade сообщений, hover-scale кнопок, бегущий индикатор «печатает…»
- Истории: горизонтальный ряд кружков + сетка превью + полноэкранный просмотрщик
- Каналы: карточки с иконкой, описанием и кнопкой подписки
- Контакты: секции «Онлайн сейчас» + «Все контакты», профиль с действиями
- Настройки: профиль, оформление, уведомления, конфиденциальность, хранилище, информация
- Уведомления: список с группировкой и подсветкой непрочитанных
- Горячие клавиши: `Alt+1..6` для переключения вкладок, `Esc` для закрытия истории, `Enter` для отправки

## Сделано командой Nexus
