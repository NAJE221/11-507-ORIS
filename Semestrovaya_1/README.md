 <p align="center"><img src="docs/hearthstone-logo.png" alt="Hearthstone" width="300"></p>

<h1 align="center">Hearthstone Cards</h1>

> Примечание: это не официальный сайт с карточками Hearthstone. Сделан в целях обучения.

### О проекте

*Проект представляет собой веб-сайт с базой карт Hearthstone (100 штук), разработанный на C# с использованием собственного HTTP-фреймворка.*

### Основные возможности

+ Просмотр коллекции карт Hearthstone.
+ Поиск карт по названию.
+ Фильтрация по различным характеристикам.
+ Сортировка карточек.
+ Группировка карт по классам.
+ Просмотр подробной информации о карте.
+ Динамическая загрузка результатов без перезагрузки страницы.


<h2 align="center">Технологии</h2>

<p align="center">
  <img src="https://skillicons.dev/icons?i=cs,dotnet,postgres,js,html,css,docker&perline=7"
       width="310"
       alt="Technologies"/>
</p>

<h2 align="center">Запуск проекта</h2>

### Docker (рекомендовано)

1) Для запуска проекта необходимо установить [Docker Desktop](https://www.docker.com/products/docker-desktop/).

2) В корневой директории проекта создайте файл **.env** (*именно .env*) рядом с **docker-compose.yml**.
    
3) **Заполните его следующими параметрами:**
```env
# Настройки базы данных

# Не менять! 
DB_HOST=database

DB_PORT=5432
DB_USERNAME=впишите_имя_пользователя
DB_PASSWORD=впишите_пароль
DB_DATABASE=впишите_название_базы_данных

# Настройки сервера

# Не менять!
SERVER_HOST=*

SERVER_PORT=8080

SERVER_PATH=hearthstone
```

4) Откройте **терминал** в *корневой директории* проекта и выполните команду:
   
```bash 
docker compose up --build -d
```

5) Далее введите в **терминале** **Обязательно!** :
```bash
docker compose attach server
```
*Примечание: У вас сразу появится сразу возможность что то ввести в нее*

1) Далее введите для запуска:
   + **stasrt** / **1** и нажмите ``Enter``
  
**В консоли должно высветиться**

  ![alt text](docs/console-result.png)

7) Далее заходите на: http://localhost:8080/hearthstone

#### ГОТОВО! Сайт работает, Вы можете наслаждаться его функционалом!


### Ручной способ
---
**Перед запуском проекта** необходимо установить:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [PostgreSQL 17](https://www.postgresql.org/download/)

**Установка необходимых NuGet-пакетов**

Откройте терминал в корневой директории проекта и выполните:

`dotnet restore MiniHttpServer/MiniHttpServer.csproj`

**Создание базы данных**

1. Запустите PostgreSQL.
2. Создайте базу данных с названием , например `hearthstone_db`.
3. Выполните SQL-скрипты из директории `db` в следующем порядке:
   - `01-init.sql` *Скрипт инициализации структуры базы данных.*
   - `02-seed.sql` *Скрипт заполнения базы данных карточками.*

**Настройка подключения**

Откройте файл `MiniHttpServer\settings.local.json` и укажите параметры подключения к PostgreSQL и настройки сервера.

Пример структуры настроек:

```json
{
  "ServerSettings": {
    "Host": "127.0.0.1",
    "Port": 8080,
    "Path": "ваш_path"
  },
  "DatabaseServerSettings": {
    "Host": "localhost",
    "Port": 5432,
    "Username": "имя_пользователя",
    "Password": "ваш_пароль",
    "DataBase": "название_бд"
  }
}
```

**Запуск приложения**

Откройте терминал в корневой директории проекта и выполните:

```bash
dotnet run --project MiniHttpServer/MiniHttpServer.csproj
```

**Далее появится окно:**

![alt text](docs/terminal.png)

+ Ведите `start`/`1` для запуска. Переходите по: 

  http://localhost:8080/hearthstone


#### ГОТОВО! Сайт работает, Вы можете наслаждаться его функционалом!
  