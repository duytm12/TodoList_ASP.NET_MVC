# TodoList Application

A clean architecture ASP.NET Core MVC todo list application with soft delete functionality.

## Features

- ✅ Create, view, and manage todo items
- 📅 Due date with optional time (defaults to 12:00 AM)
- ✓ Mark items as completed/incomplete
- 🗑️ Soft delete (items can be viewed in deleted list)
- 🔄 Toggle to show/hide deleted items
- 📊 Automatic sorting: incomplete items by due date first, then completed items

## Architecture

Clean Architecture with separation of concerns:

- **Entities**: Domain models (`TodoItem`)
- **UseCases**: Business logic (`TodoListManager`, `ITodoItemRepository`)
- **Infrastructure**: Data access (`InMemoryTodoItemRepository`)
- **TodoList (MVC)**: Presentation layer (Controllers, Views, Models)

## Project Structure

```
TodoList/
├── Entities/          # Domain entities
├── UseCases/          # Business logic & interfaces
├── Infrastructure/    # Repository implementations
├── TodoList/          # MVC application
│   ├── Controllers/
│   ├── Views/
│   └── Models/
└── TestProject/       # Unit tests
```

## Getting Started

1. **Prerequisites**: .NET 10.0 SDK
2. **Run**: `dotnet run --project TodoList/TodoList.csproj`
3. **Access**: Navigate to the URL shown in the console (typically `https://localhost:5001`)

## Key Technologies

- ASP.NET Core MVC
- Bootstrap 5
- Dependency Injection
- Repository Pattern

## Testing

Run tests with: `dotnet test`
