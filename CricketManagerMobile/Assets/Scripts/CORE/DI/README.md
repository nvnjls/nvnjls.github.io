# CORE.DI Module Guide

Lightweight dependency injection and event/command binding used across the project.

## Key Parts
- `InjectionBinder`: registers singletons/transients and resolves instances; property/field injection via `[Inject]`.
- `CommandBinder`: binds events to commands; when an event dispatches, bound commands execute.
- `BaseCoreEvent<T>`: strongly-typed event with listener management (`AddListener`, `RemoveListener`, `Dispatch`).
- `View`: base MonoBehaviour with helpers like `BindEvent` to track and auto-unsubscribe listeners.
- `ICommand<T>`: command interface with `Execute(T payload)`.

## Registering Dependencies
```csharp
// In a context (e.g., CoreContext subclass)
InjectionBinder.BindSingleton<ServiceInterface, ServiceImplementation>();
InjectionBinder.BindTransient<IFoo, Foo>(); // new instance per resolve
```

## Resolving and Injecting
```csharp
public class MyConsumer
{
    [Inject] private ServiceInterface _service;

    public void DoWork()
    {
        _service.DoThing();
    }
}

// When created via InjectionBinder, fields/properties marked [Inject] are populated:
var consumer = InjectionBinder.Resolve<MyConsumer>();
```

## Creating and Dispatching Events
```csharp
public class CountrySelectedEvent : BaseCoreEvent<string> { }

// Dispatching from a view or system:
_countrySelectedEvent.Dispatch(countryId);
```

Listeners can be added manually or via `View.BindEvent` (which handles unbinding on disable/destroy):
```csharp
BindEvent(_countrySelectedEvent, OnCountrySelected);
private void OnCountrySelected(string countryId) { /* ... */ }
```

## Binding Commands to Events
```csharp
// In a context during setup:
CommandBinder.Bind<CountrySelectedEvent, string>()
    .To<CountrySelectedCommand>()   // saves selection
    .To<AdvanceToTeamCommand>();    // advances UI
```

`CommandBinder` subscribes each bound command’s `Execute` method as a listener on the event. When `CountrySelectedEvent.Dispatch(...)` runs, all bound commands execute in order.

### Command Example
```csharp
public class CountrySelectedCommand : ICommand<string>
{
    public void Execute(string payload)
    {
        // persist country, update state, etc.
    }
}
```

## Lifecycle Notes
- `BaseCoreEvent<T>.AddListener` ignores duplicate handlers and throws on null.
- `View.BindEvent` guards against double-binding and records unbinders.
- `View` automatically unbinds tracked listeners in `OnDisable` and `OnDestroy`.

## Quick Setup Pattern
1) Define events by inheriting `BaseCoreEvent<T>`.
2) Define commands by implementing `ICommand<T>` with `Execute(T payload)`.
3) Bind events to commands in your context via `CommandBinder.Bind<>()...To<>()`.
4) Inject events into views/systems, `Dispatch` them where appropriate, and use `BindEvent` to react. 
