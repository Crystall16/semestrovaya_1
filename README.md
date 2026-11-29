# Семестровая работа ОРИС (группа 541): сайт-документация по настольной игре + игра

Сайт с документацией по настольной игре и сама игра для двух игроков за одним компьютером.
Игра — **Реверси** (доска 8×8, чёрные и белые фишки).
Всё сделано своими руками на C# (.NET 8) без ASP.NET: свой HTTP-сервер, свой MVC, свой шаблонизатор и своя ORM.

## Что где лежит

```
src/ReversiSait/
  Program.cs                 — точка входа: настройки, цепочка обработчиков, запуск сервера
  settings.json              — адрес сервера и строка подключения к PostgreSQL
  Framework/                 — «движок» (своя реализация)
    Http/HttpServer.cs       — сервер на HttpListener + централизованная обработка ошибок
    Handlers/                — цепочка: статика -> контроллеры -> 404; Router — маршруты с {id}
    Attributes/              — [HttpController], [Get], [Post]
    Mvc/                     — базовый Controller, ActionResult, ViewRenderer (layout)
    Template/TemplateEngine.cs — шаблонизатор
    Orm/                     — ORM: [Table]/[Column]/[Key], EntityMap, SqlBuilder, Orm<T>
  Models/                    — 4 сущности: User, DocSection, Match, Comment
  Repositories/              — репозитории поверх ORM
  Services/                  — Validator (регулярные выражения), AuthService (вход по cookie)
  Controllers/               — Home, Docs, Game, Auth, Admin
  Game/                      — ИГРА: IGame (интерфейс), GameFactory, ReversiGame (правила реверси)
  Views/                     — HTML-шаблоны страниц
  static/                    — CSS, JS (валидация, счётчик символов, игровое поле с AJAX), шрифты PT Sans/PT Serif (OFL)
sql/01_schema.sql, 02_seed.sql — создание таблиц и начальные данные
sql/03_add_match_code.sql   — миграция для старой базы: случайный код партии (столбец code)
sql/04_extended_game.sql    — миграция для старой базы: поля game, player3_name, player4_name
tests/ReversiSait.Tests/        — модульные тесты xUnit (сервер, ORM, шаблонизатор, игра, валидация)
```

## Запуск локально

1. Установить .NET 8 SDK и PostgreSQL.
2. Создать базу и применить скрипты:
   ```
   psql -U postgres -c "CREATE DATABASE reversisait"
   psql -U postgres -d reversisait -f sql/01_schema.sql
   psql -U postgres -d reversisait -f sql/02_seed.sql
   ```
3. Если логин/пароль PostgreSQL другие — поправить `ConnectionString` в `src/ReversiSait/settings.json`.
4. Запустить:
   ```
   cd src/ReversiSait
   dotnet run
   ```
5. Открыть http://localhost:8888/

Тесты: `dotnet test` в корне проекта.

## Учётные записи из seed

| Логин  | Пароль    | Роль  |
|--------|-----------|-------|
| admin  | admin123  | admin |
| player | player123 | user  |

## Как это работает (кратко)

- **Сервер.** `HttpServer` принимает запросы `HttpListener`-ом и отдаёт их цепочке обработчиков.
  Любое исключение ловится в `HttpServer.ProcessAsync`: пользователь видит страницу ошибки со ссылкой на главную, сервер продолжает работать.
  `HttpException(код, текст)` — для ошибок клиента (400, 403, 404).
- **MVC.** Контроллер — класс с `[HttpController("game")]`, действия — методы с `[Get("{id}")]`/`[Post("start")]`.
  Параметры метода заполняются по имени из адреса, строки запроса и формы (`int` или `string`).
  Действие возвращает `View(...)`, `Json(...)` или `Redirect(...)`.
- **Шаблонизатор.** `${Name}`, `${item.Title}` — вставка с экранированием HTML; `$raw{Body}` — без экранирования;
  `$if(Cond) ... $else ... $endif` (Cond: `Prop`, `!Prop`, `Prop == значение`); `$foreach(item in Items) ... $endfor`.
- **ORM.** По атрибутам `[Table]`, `[Column]`, `[Key]` строится карта класса, `SqlBuilder` генерирует SQL только с параметрами `@имя`
  (защита от SQL-инъекций), `Orm<T>` даёт `GetAll`, `GetById`, `Where(столбец, значение)`, `Insert`, `Update`, `Delete`.
- **Валидация.** На клиенте (`static/js/site.js`, атрибуты `data-pattern`) и на сервере (`Services/Validator.cs`) одни и те же регулярные выражения.
- **AJAX.** Ход в игре: `POST /game/{id}/move` (row, col) → JSON с новым состоянием → поле перерисовывается без перезагрузки.
- **Админка** `/admin`: вход под admin, CRUD разделов документации (редактор Quill) и отзывов.

## Игра Реверси

- Правила в коде: `src/ReversiSait/Game/ReversiGame.cs` — стартовая расстановка, проверка хода и переворот фишек
  в 8 направлениях, пропуск хода, конец партии, победитель по числу фишек.
- Сайт работает с игрой только через интерфейс `Game/IGame.cs`; какая игра используется, решает `Game/GameFactory.cs`.
- Сервер отдаёт браузеру состояние: поле, допустимые ходы (подсвечиваются точками), счёт, чей ход, сообщение о пасе.
- Вид доски и фишек — блок `<style>` в `Views/game/play.html`.

## Две версии игры и переключение

- `Reversi` — обычная Реверси на двоих (`Game/ReversiGame.cs`), включена по умолчанию.
- `ReversiExtended` — расширенная на 3–4 игроков по мотивам Rolit (`Game/ExtendedReversiGame.cs`):
  к чёрным и белым добавляются красные и синие фишки, захват обязателен, если он возможен,
  иначе фишку можно поставить рядом с любой другой; пасов нет; конец — когда доска заполнена.

Переключение — одна строка в `src/ReversiSait/settings.json`:
```
"Game": "ReversiExtended"
```
(или `"Reversi"`; если строки нет — обычная). Нужно перезапустить сайт. Название сохраняется в каждой партии
(столбец `matches.game`), поэтому старые партии открываются своей игрой. Выбор класса по названию — `Game/GameFactory.cs`.

## Коды партий

Партия открывается по случайному коду: `/game/{code}` (Guid без дефисов), ход — `POST /game/{code}/move`.
Внутренний `id` (SERIAL) остаётся первичным ключом. Для базы, созданной раньше, выполнить `sql/03_add_match_code.sql`.