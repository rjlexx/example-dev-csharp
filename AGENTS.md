# AGENTS.md

## Структура проекта и организация модулей

Проект представляет собой микросервисное приложение для управления страховыми полисами на .NET 8.

### Основные сервисы
- `AuthService/` - аутентификация и управление пользователями
- `PolicyService/` - управление полисами и предложениями
- `PolicySearchService/` - поиск полисов
- `PaymentService/` - обработка платежей и счета
- `ChatService/` - чат для агентов (SignalR)
- `DashboardService/` - аналитика и отчёты
- `PricingService/` - ценообразование
- `AgentPortalApiGateway/` - API Gateway (Ocelot)
- `BlazorWasmClient/` - клиентское приложение (Blazor WASM)

### Тестовые проекты
Каждый сервис имеет соответствующие тестовые проекты:
- `.Test/` - модульные тесты
- `.IntegrationTest/` - интеграционные тесты
- `.E2ETest/` - end-to-end тесты

### Организация кода
- `Domain/` - бизнес-логика и сущности
- `Commands/` - обработчики команд (CQRS)
- `Queries/` - обработчики запросов (CQRS)
- `Controllers/` - API контроллеры
- `Messaging/SignalR/` - обмен сообщениями через SignalR
- `Listeners/` - обработчики событий
- `DataAccess/` - доступ к данным (EF Core, InMemory)

## Команды сборки, тестирования и разработки

```bash
# Сборка всего решения
dotnet build

# Запуск всех тестов
dotnet test

# Запуск тестов для конкретного сервиса
dotnet test PolicyService.Test/PolicyService.Test.csproj

# Запуск интеграционных тестов
dotnet test PolicyService.IntegrationTest/

# Запуск E2E тестов
dotnet test ChatService.E2ETest/

# Запуск конкретного сервиса (development mode)
dotnet run --project AuthService/AuthService.csproj

# Запуск с определенной конфигурацией
dotnet run --project PolicyService/PolicyService.csproj --configuration Release
```

## Стиль кода и правила именования

### Соглашения об именовании
- **Классы**: PascalCase (`PolicyService`, `CreateOfferHandler`)
- **Методы и свойства**: PascalCase (`GetPolicyDetails`, `IsActive`)
- **Локальные переменные**: camelCase (`policyId`, `totalAmount`)
- **Параметры методов**: camelCase
- **Интерфейсы**: префикс `I` в PascalCase (`IPolicyRepository`, `IUnitOfWork`)
- **Частные поля**: префикс `_` в camelCase (`_repository`, `_pricingService`)

### Отступы и форматирование
- Использовать 4 пробела для отступов
- Открытые скобки `{` на новой строке
- Максимальная длина строки: 120 символов

### Тестирование
- **Имена тестов**: `[MethodName]_Given[Scenario]_When[Action]_Then[Expected]`
  - Пример: `CreatePolicy_GivenValidData_WhenCalled_ThenReturnsSuccess`
- Покрытие кода тестами: стремиться к > 70%
- Использовать AAA паттерн (Arrange-Act-Assert)

### Архитектурные паттерны
 프로ект использует CQRS и Domain-Driven Design:
- Использовать отдельные проектные `Api` для команд/запросов (`PolicyService.Api/Commands/CreateOfferCommand.cs`)
- Избегать бизнес-логики в контроллерах
- Все изменения состояния через команды (Commands)
- Чтение через запросы (Queries)

## Рекомендации по VCS: коммиты и пулл реквесты

### Соглашения о коммитах
Использовать формат `[type]: description`:
- `feat:` - новая функциональность (`feat: add policy search filters`)
- `fix:` - исправление бага (`fix: resolve payment calculation error`)
- `refactor:` - рефакторинг кода (`refactor: extract payment domain logic`)
- `test:` - добавление тестов (`test: add integration tests for policy service`)
- `docs:` - документация (`docs: update API documentation`)

### Pull Request требования
- Чёткое описание изменений в теле PR
- Связь с issue (когда применимо): `Resolves #123`
- Все тесты должны проходить
- Код должен следовать правилам стиля проекта
- Для новых функций добавить соответствующие тесты
- Для критических изменений обновить `README.md` или документацию API

### Ветвление
- Основная ветка: `main`
- Новые функции: ветки с именем `feature/feature-name` или `fix/feature-name`
- Обновление документации: ветки типа `docs/update-name`

## Специфичные инструкции

### Запуск системы локально
Для запуска всей системы используете `MicroservicesOrchestrator/`:
```bash
dotnet run --project MicroservicesOrchestrator/MicroservicesOrchestrator.csproj
```

### Промежуточные (InMemory) репозитории
Во время разработки и тестирования сервисы могут использовать InMemory репозитории вместо реальной базы данных. Это настраивается в `appsettings.Development.json`.

### SignalR и обмен сообщениями
Все подписки на события через SignalR находятся в директориях `Messaging/SignalR/` каждого сервиса. Обработчики событий размещаются в `Listeners/`.

### Конфигурация сервисов
Конфигурация запуска каждого сервиса находится в соответствующем файле `Startup.cs` для сервисов на ASP.NET Core 3.1 и в `Program.cs` для новых сервисов на minimal API.