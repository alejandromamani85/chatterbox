# ChatterBox 💬

Real-time chat application exploring SignalR's strongly-typed hubs and Blazor Server's component model. Built to experiment with WebSocket-based communication patterns in .NET 9.

![screenshot.jpg](screenshot.jpg)

## Stack

- ASP.NET Core 9.0 / Blazor Server
- SignalR (strongly-typed hubs)
- Entity Framework Core + SQLite
- ASP.NET Core Identity

## Architecture

The project follows a clean separation of concerns with abstraction layers for both client and server communication:

- **Strongly-typed SignalR hub** (`IChatHub`, `IChatClient`) - compile-time safety for real-time messages
- **Service layer** wrapping `HubConnection` lifecycle management
- **Scoped chat service** with proper async disposal patterns
- **Component-based UI** with authentication state integration

The `ChatService` encapsulates SignalR client connection handling, exposing a clean async API for the Blazor components while managing connection state and message subscriptions internally.

## Key Implementation Details

- Hub connections initialized via DI-injected `NavigationManager` for proper URL resolution
- Event subscriptions returned as `IDisposable` for proper cleanup in component lifecycle
- Auth-gated hub access with claims-based user identification
- JavaScript interop for DOM manipulation (auto-scroll) where Blazor's rendering model has limitations

## Running It

```bash
git clone https://github.com/yourusername/ChatterBox.git
cd ChatterBox
dotnet restore
dotnet run --project ChatterBox
```



## Notes

This was a side project to get hands-on with SignalR's broadcast patterns and Blazor's server-side rendering model. The strongly-typed hub approach proved cleaner than string-based invocation.

---

Exploring real-time communication patterns in modern .NET

