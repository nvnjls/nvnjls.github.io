using System;
using System.Collections.Generic;
using UnityEngine;
using CORE.DI.CustomEvents;

namespace CORE.DI
{
    /// <summary>
    /// Binds events to one or more command types and executes them when invoked.
    /// </summary>
    public class CommandBinder
    {
        private readonly InjectionBinder _injectionBinder;
        private readonly Dictionary<Type, List<Type>> _eventToCommands = new();

        public CommandBinder(InjectionBinder injectionBinder)
        {
            _injectionBinder = injectionBinder ?? throw new ArgumentNullException(nameof(injectionBinder));
        }

        public BindExpression<TPayload> Bind<TEvent, TPayload>()
            where TEvent : BaseCoreEvent<TPayload>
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
            where TEvent : BaseCoreEventNoPayload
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

        public class BindExpression<TPayload>
        {
            private readonly CommandBinder _binder;
            private readonly Type _eventType;
            private readonly BaseCoreEvent<TPayload> _eventInstance;

            public BindExpression(CommandBinder binder, Type eventType, BaseCoreEvent<TPayload> eventInstance)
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
        }

        public class BindExpression
        {
            private readonly CommandBinder _binder;
            private readonly Type _eventType;
            private readonly BaseCoreEventNoPayload _eventInstance;

            public BindExpression(CommandBinder binder, Type eventType, BaseCoreEventNoPayload eventInstance)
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

        private BaseCoreEvent<TPayload> ResolveEvent<TPayload>(Type eventType)
        {
            var instance = _injectionBinder.Resolve(eventType) as BaseCoreEvent<TPayload>;
            if (instance == null)
            {
                throw new InvalidOperationException($"[CommandBinder] Event {eventType.Name} is not bound as BaseCoreEvent<{typeof(TPayload).Name}>.");
            }

            return instance;
        }

        private BaseCoreEventNoPayload ResolveEvent(Type eventType)
        {
            var instance = _injectionBinder.Resolve(eventType) as BaseCoreEventNoPayload;
            if (instance == null)
            {
                throw new InvalidOperationException($"[CommandBinder] Event {eventType.Name} is not bound as BaseCoreEventNoPayload.");
            }

            return instance;
        }
    }
}
