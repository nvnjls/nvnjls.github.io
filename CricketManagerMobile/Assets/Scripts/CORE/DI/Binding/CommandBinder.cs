using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using CORE.DI.CustomEvents;

namespace CORE.DI
{
    /// <summary>
    /// Binds events to one or more command types and executes them when invoked.
    /// </summary>
    public class EventBinder
    {
        private readonly InjectionBinder _injectionBinder;
        private readonly Dictionary<Type, List<Type>> _eventToCommands = new();

        public EventBinder(InjectionBinder injectionBinder)
        {
            _injectionBinder = injectionBinder ?? throw new ArgumentNullException(nameof(injectionBinder));
        }

        public BindExpression<TPayload> Bind<TEvent, TPayload>()
            where TEvent : CoreEvent<TPayload>
        {
            var eventType = typeof(TEvent);
            if (!_eventToCommands.ContainsKey(eventType))
            {
                _eventToCommands[eventType] = new List<Type>();
            }
            EnsureEventBinding(eventType);
            var eventInstance = ResolveEvent<TPayload>(eventType);
            return new BindExpression<TPayload>(this, eventType, eventInstance);
        }

        public BindExpression Bind<TEvent>()
            where TEvent : CoreEvent
        {
            var eventType = typeof(TEvent);
            if (!_eventToCommands.ContainsKey(eventType))
            {
                _eventToCommands[eventType] = new List<Type>();
            }
            EnsureEventBinding(eventType);
            var eventInstance = ResolveEvent(eventType);
            return new BindExpression(this, eventType, eventInstance);
        }

        /// <summary>
        /// Binds a payloaded event without requiring the payload type to be specified explicitly.
        /// </summary>
        /// <remarks>
        /// Useful when callers want to bind by event type only: CommandBinder.Bind<SomeEvent>().To<SomeCommand>();
        /// </remarks>
        public BindExpressionDynamic BindEvent<TEvent>() where TEvent : class
        {
            var eventType = typeof(TEvent);

            // Determine if TEvent inherits BaseCoreEvent<T> or BaseCoreEventNoPayload.
            var payloadType = GetPayloadType(eventType);
            if (payloadType == null)
            {
                throw new InvalidOperationException($"[CommandBinder] Event {eventType.Name} must inherit BaseCoreEvent<T> or BaseCoreEventNoPayload.");
            }

            if (!_eventToCommands.ContainsKey(eventType))
            {
                _eventToCommands[eventType] = new List<Type>();
            }

            EnsureEventBinding(eventType);
            var eventInstance = _injectionBinder.Resolve(eventType);

            if (payloadType == typeof(void))
            {
                var noPayloadEvent = eventInstance as CoreEvent;
                if (noPayloadEvent == null)
                {
                    throw new InvalidOperationException($"[CommandBinder] Event {eventType.Name} is not bound as BaseCoreEventNoPayload.");
                }

                return new BindExpressionDynamic(this, eventType, typeof(void), noPayloadEvent);
            }

            var typedEvent = eventInstance as CoreEvent<object>;
            // We can't cast directly to BaseCoreEvent<TPayload> without knowing TPayload at compile-time, so just pass the object instance.
            return new BindExpressionDynamic(this, eventType, payloadType, eventInstance);
        }

        private static Type GetPayloadType(Type eventType)
        {
            var current = eventType;
            while (current != null && current != typeof(object))
            {
                if (current.IsGenericType && current.GetGenericTypeDefinition() == typeof(CoreEvent<>))
                {
                    return current.GetGenericArguments()[0];
                }

                if (current == typeof(CoreEvent))
                {
                    // Use void marker to distinguish no-payload path.
                    return typeof(void);
                }

                current = current.BaseType;
            }

            return null;
        }

        public class BindExpression<TPayload>
        {
            private readonly EventBinder _binder;
            private readonly Type _eventType;
            private readonly CoreEvent<TPayload> _eventInstance;

            public BindExpression(EventBinder binder, Type eventType, CoreEvent<TPayload> eventInstance)
            {
                _binder = binder;
                _eventType = eventType;
                _eventInstance = eventInstance;
            }

            public BindExpression<TPayload> To<TCommand>() where TCommand : class, ICommand<TPayload>
            {
                var commandType = typeof(TCommand);
                _binder.EnsureCommandBinding(commandType);

                if (!_binder._eventToCommands.TryGetValue(_eventType, out var commands))
                {
                    commands = new List<Type>();
                    _binder._eventToCommands[_eventType] = commands;
                }

                if (!commands.Contains(commandType))
                {
                    commands.Add(commandType);
                    _eventInstance.AddListener(payload =>
                    {
                        try
                        {
                            var command = (ICommand<TPayload>)_binder._injectionBinder.Resolve(commandType);
                            _binder._injectionBinder.InjectPropertiesInto(command);
                            command.Execute(payload);
                        }
                        catch (Exception ex)
                        {
                            Debug.LogError($"[CommandBinder] Failed executing command {commandType.Name} for event {_eventType.Name}: {ex.Message}");
                        }
                    });
                }

                return this;
            }

            public BindExpression<TPayload> ToAsync<TCommand>() where TCommand : class, ICommandAsync<TPayload>
            {
                var commandType = typeof(TCommand);
                _binder.EnsureCommandBinding(commandType);

                if (!_binder._eventToCommands.TryGetValue(_eventType, out var commands))
                {
                    commands = new List<Type>();
                    _binder._eventToCommands[_eventType] = commands;
                }

                if (!commands.Contains(commandType))
                {
                    commands.Add(commandType);
                    _eventInstance.AddAsyncListener(async payload =>
                    {
                        try
                        {
                            var command = (ICommandAsync<TPayload>)_binder._injectionBinder.Resolve(commandType);
                            _binder._injectionBinder.InjectPropertiesInto(command);
                            await command.ExecuteAsync(payload);
                        }
                        catch (Exception ex)
                        {
                            Debug.LogError($"[CommandBinder] Failed executing async command {commandType.Name} for event {_eventType.Name}: {ex.Message}");
                        }
                    });
                }

                return this;
            }
        }

        public class BindExpression
        {
            private readonly EventBinder _binder;
            private readonly Type _eventType;
            private readonly CoreEvent _eventInstance;

            public BindExpression(EventBinder binder, Type eventType, CoreEvent eventInstance)
            {
                _binder = binder;
                _eventType = eventType;
                _eventInstance = eventInstance;
            }

            public BindExpression To<TCommand>() where TCommand : class, ICommand
            {
                var commandType = typeof(TCommand);
                _binder.EnsureCommandBinding(commandType);

                if (!_binder._eventToCommands.TryGetValue(_eventType, out var commands))
                {
                    commands = new List<Type>();
                    _binder._eventToCommands[_eventType] = commands;
                }

                if (!commands.Contains(commandType))
                {
                    commands.Add(commandType);
                    _eventInstance.AddListener(() =>
                    {
                        try
                        {
                            var command = (ICommand)_binder._injectionBinder.Resolve(commandType);
                            _binder._injectionBinder.InjectPropertiesInto(command);
                            command.Execute();
                        }
                        catch (Exception ex)
                        {
                            Debug.LogError($"[CommandBinder] Failed executing command {commandType.Name} for event {_eventType.Name}: {ex.Message}");
                        }
                    });
                }

                return this;
            }

            public BindExpression ToAsync<TCommand>() where TCommand : class, ICommandAsync
            {
                var commandType = typeof(TCommand);
                _binder.EnsureCommandBinding(commandType);

                if (!_binder._eventToCommands.TryGetValue(_eventType, out var commands))
                {
                    commands = new List<Type>();
                    _binder._eventToCommands[_eventType] = commands;
                }

                if (!commands.Contains(commandType))
                {
                    commands.Add(commandType);
                    _eventInstance.AddAsyncListener(async () =>
                    {
                        try
                        {
                            var command = (ICommandAsync)_binder._injectionBinder.Resolve(commandType);
                            _binder._injectionBinder.InjectPropertiesInto(command);
                            await command.ExecuteAsync();
                        }
                        catch (Exception ex)
                        {
                            Debug.LogError($"[CommandBinder] Failed executing async command {commandType.Name} for event {_eventType.Name}: {ex.Message}");
                        }
                    });
                }

                return this;
            }
        }

        /// <summary>
        /// Non-generic bind expression that infers payload type at runtime.
        /// </summary>
        public class BindExpressionDynamic
        {
            private readonly EventBinder _binder;
            private readonly Type _eventType;
            private readonly Type _payloadType; // void indicates no payload
            private readonly object _eventInstance;

            public BindExpressionDynamic(EventBinder binder, Type eventType, Type payloadType, object eventInstance)
            {
                _binder = binder;
                _eventType = eventType;
                _payloadType = payloadType;
                _eventInstance = eventInstance;
            }

            public BindExpressionDynamic To<TCommand>() where TCommand : class
            {
                var commandType = typeof(TCommand);
                _binder.EnsureCommandBinding(commandType);

                if (!_binder._eventToCommands.TryGetValue(_eventType, out var commands))
                {
                    commands = new List<Type>();
                    _binder._eventToCommands[_eventType] = commands;
                }

                if (!commands.Contains(commandType))
                {
                    commands.Add(commandType);

                    try
                    {
                        if (_payloadType == typeof(void))
                        {
                            BindNoPayload(commandType);
                        }
                        else
                        {
                            BindWithPayload(commandType);
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError($"[CommandBinder] Failed binding command {commandType.Name} for event {_eventType.Name}: {ex.Message}");
                    }
                }

                return this;
            }

            public BindExpressionDynamic ToAsync<TCommand>() where TCommand : class
            {
                var commandType = typeof(TCommand);
                _binder.EnsureCommandBinding(commandType);

                if (!_binder._eventToCommands.TryGetValue(_eventType, out var commands))
                {
                    commands = new List<Type>();
                    _binder._eventToCommands[_eventType] = commands;
                }

                if (!commands.Contains(commandType))
                {
                    commands.Add(commandType);

                    try
                    {
                        if (_payloadType == typeof(void))
                        {
                            BindNoPayloadAsync(commandType);
                        }
                        else
                        {
                            BindWithPayloadAsync(commandType);
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError($"[CommandBinder] Failed binding async command {commandType.Name} for event {_eventType.Name}: {ex.Message}");
                    }
                }

                return this;
            }

            private void BindNoPayload(Type commandType)
            {
                if (_eventInstance is not CoreEvent noPayloadEvent)
                {
                    throw new InvalidOperationException($"[CommandBinder] Event {_eventType.Name} is not a BaseCoreEventNoPayload instance.");
                }

                noPayloadEvent.AddListener(() =>
                {
                    try
                    {
                        var command = (ICommand)_binder._injectionBinder.Resolve(commandType);
                        _binder._injectionBinder.InjectPropertiesInto(command);
                        command.Execute();
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError($"[CommandBinder] Failed executing command {commandType.Name} for event {_eventType.Name}: {ex.Message}");
                    }
                });
            }

            private void BindNoPayloadAsync(Type commandType)
            {
                if (_eventInstance is not CoreEvent noPayloadEvent)
                {
                    throw new InvalidOperationException($"[CommandBinder] Event {_eventType.Name} is not a BaseCoreEventNoPayload instance.");
                }

                noPayloadEvent.AddAsyncListener(async () =>
                {
                    try
                    {
                        var command = (ICommandAsync)_binder._injectionBinder.Resolve(commandType);
                        _binder._injectionBinder.InjectPropertiesInto(command);
                        await command.ExecuteAsync();
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError($"[CommandBinder] Failed executing async command {commandType.Name} for event {_eventType.Name}: {ex.Message}");
                    }
                });
            }

            private void BindWithPayload(Type commandType)
            {
                var addListener = _eventInstance.GetType().GetMethod("AddListener");
                if (addListener == null)
                {
                    throw new InvalidOperationException($"[CommandBinder] Event {_eventType.Name} does not expose AddListener.");
                }

                // Build Action<TPayload> delegate to the generic handler.
                var handlerMethod = typeof(BindExpressionDynamic).GetMethod(nameof(HandleEvent), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var genericHandler = handlerMethod!.MakeGenericMethod(_payloadType, commandType);
                var delegateType = typeof(Action<>).MakeGenericType(_payloadType);
                var listener = Delegate.CreateDelegate(delegateType, this, genericHandler);

                addListener.Invoke(_eventInstance, new object[] { listener });
            }

            private void BindWithPayloadAsync(Type commandType)
            {
                var addListener = _eventInstance.GetType().GetMethod("AddAsyncListener");
                if (addListener == null)
                {
                    throw new InvalidOperationException($"[CommandBinder] Event {_eventType.Name} does not expose AddAsyncListener.");
                }

                var handlerMethod = typeof(BindExpressionDynamic).GetMethod(nameof(HandleEventAsync), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var genericHandler = handlerMethod!.MakeGenericMethod(_payloadType, commandType);
                var delegateType = typeof(Func<,>).MakeGenericType(_payloadType, typeof(Task));
                var listener = Delegate.CreateDelegate(delegateType, this, genericHandler);

                addListener.Invoke(_eventInstance, new object[] { listener });
            }

            // Called via reflection; TPayload and TCommand are supplied at runtime.
            private void HandleEvent<TPayload, TCommand>(TPayload payload)
                where TCommand : class, ICommand<TPayload>
            {
                try
                {
                    var command = (ICommand<TPayload>)_binder._injectionBinder.Resolve(typeof(TCommand));
                    _binder._injectionBinder.InjectPropertiesInto(command);
                    command.Execute(payload);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[CommandBinder] Failed executing command {typeof(TCommand).Name} for event {_eventType.Name}: {ex.Message}");
                }
            }

            private async Task HandleEventAsync<TPayload, TCommand>(TPayload payload)
                where TCommand : class, ICommandAsync<TPayload>
            {
                try
                {
                    var command = (ICommandAsync<TPayload>)_binder._injectionBinder.Resolve(typeof(TCommand));
                    _binder._injectionBinder.InjectPropertiesInto(command);
                    await command.ExecuteAsync(payload);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[CommandBinder] Failed executing async command {typeof(TCommand).Name} for event {_eventType.Name}: {ex.Message}");
                }
            }
        }

        private void EnsureEventBinding(Type eventType)
        {
            if (_injectionBinder.IsBound(eventType))
            {
                // If the existing binding resolves to the correct event type, keep it; otherwise replace.
                var existing = _injectionBinder.Resolve(eventType);
                if (existing != null && eventType.IsInstanceOfType(existing))
                {
                    return;
                }
            }

            var instance = Activator.CreateInstance(eventType);
            _injectionBinder.BindSingleton(eventType, instance);
        }

        private void EnsureCommandBinding(Type commandType)
        {
            if (!_injectionBinder.IsBound(commandType))
            {
                _injectionBinder.BindTransient(commandType, commandType);
            }
        }

        private CoreEvent<TPayload> ResolveEvent<TPayload>(Type eventType)
        {
            var instance = _injectionBinder.Resolve(eventType) as CoreEvent<TPayload>;
            if (instance == null)
            {
                throw new InvalidOperationException($"[CommandBinder] Event {eventType.Name} is not bound as BaseCoreEvent<{typeof(TPayload).Name}>.");
            }

            return instance;
        }

        private CoreEvent ResolveEvent(Type eventType)
        {
            var instance = _injectionBinder.Resolve(eventType) as CoreEvent;
            if (instance == null)
            {
                throw new InvalidOperationException($"[CommandBinder] Event {eventType.Name} is not bound as BaseCoreEventNoPayload.");
            }

            return instance;
        }
    }
}
