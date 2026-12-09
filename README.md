<div align="center">

<img src="assets/banner.svg" width="100%" alt="MyApp">

<br>

![C#](https://img.shields.io/badge/C%23-.NET_8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white&labelColor=0d0b1a)
![Console](https://img.shields.io/badge/Type-Console_apps-7c5cff?style=for-the-badge&labelColor=0d0b1a)
![Projects](https://img.shields.io/badge/Проектов-39-a78bfa?style=for-the-badge&labelColor=0d0b1a)
![License](https://img.shields.io/badge/License-MIT-22c55e?style=for-the-badge&labelColor=0d0b1a)

**Конспект по C# в виде 39 запускаемых мини-проектов: от `for` и массивов до классов, `ref/out` и nullable-операторов.**

[Темы](#-что-внутри) · [Запуск](#-как-запустить) · [Структура](#-структура)

</div>

---

## 📘 Что это

Учебный репозиторий: каждая папка — отдельный консольный проект `net8.0` с примерами и домашками по одной теме. Удобно открыть нужную папку, прочитать код и сразу запустить, чтобы посмотреть вывод.

Всё в одном solution — `MyApp.sln`.

## 🗂 Что внутри

<details open>
<summary><b>Ветвления и циклы</b> — 5 проектов</summary>

| Проект | Тема |
|---|---|
| `Break` | досрочный выход из цикла |
| `Continue` | пропуск итерации |
| `ЦиклFor` | цикл `for` |
| `Цикл While и Do While` | `while` и `do while` |
| `ВложенныеЦиклы` | вложенные циклы |

</details>

<details>
<summary><b>Массивы</b> — 4 проекта</summary>

| Проект | Тема |
|---|---|
| `ОдномерныеМассивы` | объявление, обход, `Length` |
| `ДвумерныеМассивы` | матрицы `[,]` |
| `ЗубчатыеМассивы` | jagged arrays `[][]` |
| `ТрехмерныеМассивы` | трёхмерные массивы |

</details>

<details>
<summary><b>Типы и переменные</b> — 5 проектов</summary>

| Проект | Тема |
|---|---|
| `Var` | неявная типизация |
| `Enum` | перечисления |
| `Nullable` | `int?`, `HasValue`, `Value` |
| `Ссылочные и Значимые типы` | stack vs heap, копирование |
| `Преобразование и приведение типов` | cast, `Convert`, `Parse` |

</details>

<details>
<summary><b>Операторы</b> — 6 проектов</summary>

| Проект | Тема |
|---|---|
| `ТернарныйОператор` | `?:` |
| `Арифметическое переполнение` | `checked` / `unchecked` |
| `ИндексыДиапазоны` | `^` и `..` |
| `Оператор объединения с NULL` | `??` |
| `Оператор присваиваия объединения со знначением NULL` | `??=` |
| `Оператор условного NULL` | `?.` и `?[]` |

</details>

<details>
<summary><b>Методы и параметры</b> — 9 проектов</summary>

| Проект | Тема |
|---|---|
| `ФункцииМетоды` | объявление и вызов |
| `Перегрузка методов` | overloads |
| `Рекурсия` | рекурсивные вызовы |
| `Необязательные параметры метода` | параметры по умолчанию |
| `Именованные параметры` | `name: value` |
| `Ключевое слово REF` | передача по ссылке |
| `Ключевое слово OUT` | выходные параметры |
| `Ключевое слово In` | `in`-параметры только для чтения |
| `Ключевое слово Params` | переменное число аргументов |

</details>

<details>
<summary><b>ООП и область видимости</b> — 4 проекта</summary>

| Проект | Тема |
|---|---|
| `Классы` | поля, свойства, конструкторы |
| `Методы и классы` | методы внутри класса |
| `Область Видимости` | локальные и глобальные переменные |
| `Конспект` | заметки и примеры по основам |

</details>

<details>
<summary><b>Практика</b> — 6 проектов</summary>

| Проект | Тема |
|---|---|
| `Практика5` | задачи по пройденному |
| `Практика6` | задачи по пройденному |
| `Практика7` | задачи по пройденному |
| `ДомашкаЮтуб` | домашка по видеоуроку |
| `Мои плюшки` | мелкие полезные приёмы |
| `Измерение времени выполнения программы` | `Stopwatch` и замеры |

</details>

## 🚀 Как запустить

**Нужен только [.NET SDK 8](https://dotnet.microsoft.com/download).** Проверка:

```bash
dotnet --version   # 8.x
```

Запуск любого проекта по имени папки:

```bash
git clone https://github.com/qubertuwu/MyApp.git
cd MyApp

dotnet run --project "ЦиклFor"
dotnet run --project "ЗубчатыеМассивы"
dotnet run --project "Ключевое слово REF"
```

Собрать и открыть всё сразу:

```bash
dotnet build MyApp.sln
code MyApp.sln        # или Rider / Visual Studio
```

> 💡 У папки `Рекурсия` в конце имени есть пробел — в кавычках это не мешает: `dotnet run --project "Рекурсия "`.

## 📂 Структура

```
MyApp/
├── MyApp.sln                     # общий solution на 39 проектов
├── Break/ … Цикл While и Do While/   # папка = проект = тема
├── ОдномерныеМассивы/ … ТрехмерныеМассивы/
├── Ключевое слово In|OUT|Params|REF/
├── Практика5/ Практика6/ Практика7/
└── assets/banner.svg
```

Каждый проект — `*.csproj` с `net8.0` и `Nullable=enable`, один `Program.cs` с примерами.

## ❓ FAQ

<details>
<summary><b>Почему папки на русском?</b></summary>

Это личный конспект: названия совпадают с темами занятий, так проще находить нужный пример.
</details>

<details>
<summary><b>`dotnet run` не находит проект</b></summary>

Имя папки нужно указывать точно, в кавычках: `dotnet run --project "Необязательные параметры метода"`.
</details>

<details>
<summary><b>Можно ли использовать код в своих проектах?</b></summary>

Да, лицензия MIT — берите, меняйте, учитесь.
</details>

## 📄 Лицензия

MIT © 2026 [qubertuwu](https://github.com/qubertuwu)

---

<div align="center">

[Telegram](https://t.me/whitelistGh0st) · [GitHub](https://github.com/qubertuwu) · [Все проекты](https://github.com/qubertuwu?tab=repositories)

</div>
