# VikingIsland

Сетевая пошаговая настольная игра (клиент-серверное приложение на C# / .NET MAUI).

## Структура проекта

* **VikingIsland.Core** — общие модели, DTO, перечисления и игровая логика.
* **VikingIsland.Server** — TCP-сервер (слушает порт `8888` на всех интерфейсах `IPAddress.Any`).
* **VikingIsland.MAUI** — кроссплатформенный клиент (подключается к `127.0.0.1:8888`).

## Требования и установка окружения

Для сборки и запуска понадобятся **.NET SDK 9** (или выше) и установленный workload **MAUI**.

### 1. Установка .NET SDK и MAUI (Windows)
Выполните в PowerShell или командной строке (желательно от имени администратора):

```powershell
winget install Microsoft.DotNet.SDK.9
dotnet workload install maui
```
*(После установки может потребоваться перезапуск терминала.)*

### 2. Проверка установки

```powershell
dotnet --info
dotnet workload list
```
В выводе `dotnet --info` должна быть версия SDK `9.x.x`, а в `dotnet workload list` — строка с `maui`.

### 3. Восстановление зависимостей и сборка

```powershell
dotnet restore
dotnet build VikingIsland.Server/VikingIsland.Server.csproj
dotnet build VikingIsland.MAUI/VikingIsland.MAUI.csproj -f net9.0-windows10.0.19041.0
```

## Запуск приложения

### 1. Запуск сервера
Откройте терминал в корневой папке решения и выполните:

```bash
dotnet run --project VikingIsland.Server
```

После успешного запуска в консоли появится сообщение:
> `Сервер запущен. Ожидание подключений...`

### 2. Запуск клиента
Откройте **второй** терминал (или запустите проект через Visual Studio / Rider) и выполните команду для вашей платформы. Например, для Windows:

```bash
dotnet run --project VikingIsland.MAUI -f net9.0-windows10.0.19041.0
```
*(Если у вас установлена другая версия SDK/таргета, укажите её вместо `net9.0-windows10.0.19041.0`.)*

### 3. Как начать игру
1. В окне клиента введите уникальное имя пользователя и нажмите кнопку подключения (адрес: `127.0.0.1`, порт: `8888`).
2. Для тестирования игры с несколькими участниками запустите ещё от 1 до 3 экземпляров клиента (игра поддерживает от **1 до 4 игроков**).
3. В лобби нажмите кнопку **Play**, чтобы начать партию.

## Примечание по сети
В файле `VikingIsland.MAUI/Pages/MainPage.xaml.cs` подключение настроено на `127.0.0.1:8888` для локального запуска. Чтобы играть по локальной сети или через VPN (например, Radmin VPN), замените `127.0.0.1` на IP-адрес хоста, на котором запущен сервер.



<br>
<br>

# Об игре

>**Цель игры:** набрать больше всех победных очков к концу партии. Для этого нужно выставлять викингов на карту, добывать ресурсы, захватывать здания, заполнять драккары, забирать трофеи и завершать стройки на личном планшете фьорда.



## Основные механики игры

### 1. Цикл хода и выставление викингов

**У каждого игрока свой цвет.**
<p>
  <img src="VikingIsland.MAUI/Resources/Images/game/vikingsModels/archer.png" width="110" alt="Archer">
  <img src="VikingIsland.MAUI/Resources/Images/game/vikingsModels/axeman.png" width="110" alt="Axeman">
  <img src="VikingIsland.MAUI/Resources/Images/game/vikingsModels/spearman.png" width="110" alt="Spearman">
  <img src="VikingIsland.MAUI/Resources/Images/game/vikingsModels/swordsman.png" width="110" alt="Swordsman">
</p>
Игроки ходят по очереди, пока у всех не закончатся фигурки викингов (в базовой логике — по 13 на игрока).

* **Обязательное действие — выставить викинга:** игрок ставит фигурку на свободную ячейку ресурса рядом с другим викингом (любого цвета) или драккаром. Занятые другими викингами ячейки ресурсов недоступны.
* **Награда за высадку:** игрок берёт соответствующий тайл ресурса (лес/древесина, пастбище/овцы, горы/золото, поле битвы/топоры) и кладёт на пустую ячейку своего планшета фьорда (после размещения тайлы не двигаются).
* **Ограничение планшета:** если пустых ячеек на планшете фьорда не осталось, новые тайлы брать нельзя.
* **Прочие действия в ход:** по условиям или по желанию игрок может захватывать здания, завершать стройки, выбирать драккар, использовать щит и получать трофей.

### 2. Захват зданий

Выставление викинга может сразу принести тайлы зданий (допускается захват нескольких зданий за один ход, если тайлов хватает):

* **Дом:** берётся по 1 тайлу дома за каждый дом, соседствующий с выставленным викингом.
  
    <img src="VikingIsland.MAUI/Resources/Images/game/world/home/home_color.png" width="110" alt="Home">

* **Сторожевая башня:** срабатывает при соединении башен своими викингами — берётся по 1 тайлу за каждую башню в связке (повторный захват возможен только при добавлении новой башни).
  
    <img src="VikingIsland.MAUI/Resources/Images/game/world/tower/tower_color.png" width="110" alt="Home">

* **Замок:** привязана к размеру связной группы своих викингов, касающейся замка — 1 тайл за каждые 4 викинга в группе (при росте группы добирают только за «новые» четвёрки, за которые ещё не получали).
  
    <img src="VikingIsland.MAUI/Resources/Images/game/world/castle/castle_color.png" width="110" alt="Home">

**Здание приняло белый облик - соответвующее здание закончилось в соответвующем тайле.**

<p>
    <img src="VikingIsland.MAUI/Resources/Images/game/world/home/home_default.png" width="110" alt="Home">
    <img src="VikingIsland.MAUI/Resources/Images/game/world/tower/tower_default.png" width="110" alt="Home">
    <img src="VikingIsland.MAUI/Resources/Images/game/world/castle/castle_default.png" width="110" alt="Home">
</p>

### 3. Ресурсы, драккары и трофеи

* **Ресурсы** — это валюта и условия для заполнения драккаров и завершения строек. Древесина, овцы , золото, топоры также дают очки.

    <p>
    <img src="VikingIsland.MAUI/Resources/Images/game/world/forest/forest_one.png" width="100" alt="Home">
    <img src="VikingIsland.MAUI/Resources/Images/game/world/knights/knight_one.png" width="100" alt="Home">
    <img src="VikingIsland.MAUI/Resources/Images/game/world/sheep/sheep_one.png" width="100" alt="Home">
    <img src="VikingIsland.MAUI/Resources/Images/game/world/golden/golden_one.png" width="100" alt="Home">
    </p>

* **Топоры** используются для получения трофеев с поля трофеев.
    <p>
  <img src="VikingIsland.MAUI/Resources/Images/game/world/axes/axes_3score.png" width="100" alt="Axes 3">
  <img src="VikingIsland.MAUI/Resources/Images/game/world/axes/axes_6score.png" width="100" alt="Axes 6">
  <img src="VikingIsland.MAUI/Resources/Images/game/world/axes/axes_10score.png" width="100" alt="Axes 10">
  <img src="VikingIsland.MAUI/Resources/Images/game/world/axes/axes_15score.png" width="100" alt="Axes 15">
  <img src="VikingIsland.MAUI/Resources/Images/game/world/axes/axes_21score.png" width="100" alt="Axes 21">
</p>

* **Драккары** заполняются ресурсами/бонусами с поля океана и приносят очки за соответствующие типы ресурсов или зданий. Их можно взять 1 раз за ход. Каждый недостроенный драккар — -5 к итоговому счёту (драккар считается достроенным, когда вокруг него есть ресурсы, указанные у него на парусе).
  
  <p>
  <img src="VikingIsland.MAUI/Resources/Images/drakkars/drakkar_castle.png" width="100" alt="Drakkar Castle">
  <img src="VikingIsland.MAUI/Resources/Images/drakkars/drakkar_forest.png" width="100" alt="Drakkar Forest">
  <img src="VikingIsland.MAUI/Resources/Images/drakkars/drakkar_golden.png" width="100" alt="Drakkar Golden">
  <img src="VikingIsland.MAUI/Resources/Images/drakkars/drakkar_home.png" width="100" alt="Drakkar Home">
  <img src="VikingIsland.MAUI/Resources/Images/drakkars/drakkar_sheep.png" width="100" alt="Drakkar Sheep">
  <img src="VikingIsland.MAUI/Resources/Images/drakkars/drakkar_tower.png" width="100" alt="Drakkar Tower">
</p>

## 4. Стройки и щиты

На планшете фьорда у каждого игрока есть стартовые стройки (порт, алтарь, дворец ярла), которые завершаются при выполнении условий и дают очки.

<p>
  <img src="VikingIsland.MAUI/Resources/Images/game/fjord/builders/altar.png" width="100" alt="Altar">
  <img src="VikingIsland.MAUI/Resources/Images/game/fjord/builders/castle_yarl.png" width="100" alt="Castle Yarl">
  <img src="VikingIsland.MAUI/Resources/Images/game/fjord/builders/port.png" width="100" alt="Port">
</p>

### Жетоны щитов (один щит можно использовать один раз за игру).

<img src="VikingIsland.MAUI/Resources/Images/game/fjord/shields/shield_doable_heroes.png" width="100" alt="Shield">

**Щит +1 герой - дает возможность сходить вторым героем за ход**

<img src="VikingIsland.MAUI/Resources/Images/game/fjord/shields/shield_double_resource.png" width="100" alt="Shield">

**Щит x2 ресурс - если игрок сходит героем после применения этого щита , то в его инвентарь попадет x2 ресурса**

<img src="VikingIsland.MAUI/Resources/Images/game/fjord/shields/shield_double_resource.png" width="100" alt="Shield">

**Щит встать на занятый тайл - позволяет сходить на уже занятый тайл.**

### 5. Конец игры и подсчёт очков

>Когда фигурки викингов исчерпаны, фиксируются итоги по планшету фьорда: ресурсы , захваченные здания, завершённые стройки, драккары и трофеи суммируются. Побеждает игрок с наибольшим счётом.

<br>

*Примечание: этот проект сделан по мотивам настольной игры «Остров викингов» в учебных целях. Ссылка на официальные правила игры: [ostrov-vikingov-rules.pdf](https://hobbygames.ru/download/rules/ostrov-vikingov-rules.pdf).*
