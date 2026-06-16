using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;

namespace Mitel.AgentIntegration.Bridge.Net48
{
    internal sealed class BridgeServer
    {
        private readonly string _assemblyPath;
        private readonly JavaScriptSerializer _json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
        private readonly object _writeLock = new object();
        private readonly Dictionary<string, Delegate> _eventHandlers = new Dictionary<string, Delegate>();
        private StreamWriter _writer;
        private object _agentClient;

        public BridgeServer(string pipeName, string assemblyPath)
        {
            PipeName = pipeName;
            _assemblyPath = assemblyPath;
        }

        public string PipeName { get; }

        public void Run()
        {
            using (var pipe = new NamedPipeServerStream(PipeName, PipeDirection.InOut, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous))
            {
                Console.Out.WriteLine(PipeName);
                Console.Out.Flush();
                pipe.WaitForConnection();

                using (var reader = new StreamReader(pipe, Encoding.UTF8))
                using (_writer = new StreamWriter(pipe, new UTF8Encoding(false)) { AutoFlush = true })
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        HandleLine(line);
                    }
                }
            }
        }

        private void CreateAgentClient()
        {
            var assembly = Assembly.LoadFrom(_assemblyPath);
            var type = assembly.GetType("Solidus.AgentIntegration.AgentClient", throwOnError: true);
            _agentClient = Activator.CreateInstance(type);
        }

        private void HandleLine(string line)
        {
            RpcRequest request = null;
            try
            {
                request = _json.Deserialize<RpcRequest>(line);
                var result = Invoke(request.Method, request.Args ?? new object[0]);
                Write(new RpcResponse { Id = request.Id, Success = true, Result = Normalize(result) });
            }
            catch (Exception ex)
            {
                var real = ex is TargetInvocationException && ex.InnerException != null ? ex.InnerException : ex;
                Write(new RpcResponse
                {
                    Id = request == null ? 0 : request.Id,
                    Success = false,
                    Error = real.Message,
                    ErrorType = real.GetType().FullName
                });
            }
        }

        private object Invoke(string methodName, object[] args)
        {
            if (string.Equals(methodName, "$Ping", StringComparison.Ordinal))
            {
                return true;
            }

            EnsureAgentClient();

            var type = _agentClient.GetType();
            var candidates = type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(m => string.Equals(m.Name, methodName, StringComparison.Ordinal) && m.GetParameters().Length == args.Length)
                .ToArray();

            if (candidates.Length == 0)
            {
                throw new MissingMethodException(type.FullName, methodName);
            }

            Exception last = null;
            foreach (var method in candidates)
            {
                try
                {
                    var converted = ConvertArguments(method.GetParameters(), args);
                    return method.Invoke(_agentClient, converted);
                }
                catch (Exception ex)
                {
                    last = ex;
                }
            }

            throw last ?? new MissingMethodException(type.FullName, methodName);
        }

        private static object[] ConvertArguments(ParameterInfo[] parameters, object[] args)
        {
            var converted = new object[args.Length];
            for (var i = 0; i < args.Length; i++)
            {
                converted[i] = ConvertValue(args[i], parameters[i].ParameterType);
            }

            return converted;
        }

        private static object ConvertValue(object value, Type targetType)
        {
            if (value == null)
            {
                return null;
            }

            var nullable = Nullable.GetUnderlyingType(targetType);
            if (nullable != null)
            {
                targetType = nullable;
            }

            if (targetType.IsInstanceOfType(value))
            {
                return value;
            }

            if (targetType.IsEnum)
            {
                return value is string s
                    ? Enum.Parse(targetType, s)
                    : Enum.ToObject(targetType, Convert.ChangeType(value, Enum.GetUnderlyingType(targetType), CultureInfo.InvariantCulture));
            }

            if (targetType == typeof(Guid))
            {
                return Guid.Parse(Convert.ToString(value, CultureInfo.InvariantCulture));
            }

            if (targetType.IsArray && value is ArrayList list)
            {
                var elementType = targetType.GetElementType();
                var array = Array.CreateInstance(elementType, list.Count);
                for (var i = 0; i < list.Count; i++)
                {
                    array.SetValue(ConvertValue(list[i], elementType), i);
                }

                return array;
            }

            return Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
        }

        private object Normalize(object value)
        {
            return Normalize(value, new HashSet<object>(ReferenceEqualityComparer.Instance), 0);
        }

        private object Normalize(object value, HashSet<object> visited, int depth)
        {
            if (value == null)
            {
                return null;
            }

            if (value is string || value is bool || value is int || value is long || value is double || value is decimal || value is float || value is short || value is byte)
            {
                return value;
            }

            var type = value.GetType();
            if (value is DateTime dateTime)
            {
                return dateTime.ToString("o", CultureInfo.InvariantCulture);
            }

            if (value is DateTimeOffset dateTimeOffset)
            {
                return dateTimeOffset.ToString("o", CultureInfo.InvariantCulture);
            }

            if (type.IsEnum)
            {
                return value.ToString();
            }

            if (depth > 8)
            {
                return new Dictionary<string, object>
                {
                    ["__type"] = type.FullName,
                    ["__truncated"] = true
                };
            }

            if (!type.IsValueType)
            {
                if (visited.Contains(value))
                {
                    return new Dictionary<string, object>
                    {
                        ["__type"] = type.FullName,
                        ["__cycle"] = true
                    };
                }

                visited.Add(value);
            }

            if (value is IEnumerable enumerable && !(value is IDictionary))
            {
                var items = new List<object>();
                foreach (var item in enumerable)
                {
                    items.Add(Normalize(item, visited, depth + 1));
                }

                return items;
            }

            var properties = new Dictionary<string, object>(StringComparer.Ordinal)
            {
                ["__type"] = type.FullName
            };
            foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (!property.CanRead || property.GetIndexParameters().Length != 0)
                {
                    continue;
                }

                try
                {
                    properties[property.Name] = Normalize(property.GetValue(value, null), visited, depth + 1);
                }
                catch (Exception ex)
                {
                    properties[property.Name] = new Dictionary<string, object>
                    {
                        ["__error"] = ex.Message,
                        ["__errorType"] = ex.GetType().FullName
                    };
                }
            }

            return properties;
        }

        private void EnsureAgentClient()
        {
            if (_agentClient != null)
            {
                return;
            }

            CreateAgentClient();
            HookEvents();
        }

        private void HookEvents()
        {
            foreach (var evt in _agentClient.GetType().GetEvents(BindingFlags.Public | BindingFlags.Instance))
            {
                try
                {
                    var handler = EventForwarder.Create(evt.EventHandlerType, evt.Name, PublishEvent);
                    evt.AddEventHandler(_agentClient, handler);
                    _eventHandlers[evt.Name] = handler;
                }
                catch
                {
                    // Some COM-style events can expose unusual signatures. Requests still work if an event cannot be attached.
                }
            }
        }

        private void PublishEvent(string eventName, object[] args)
        {
            try
            {
                Write(new RpcEvent { Event = eventName, Args = args.Select(Normalize).ToArray() });
            }
            catch (Exception ex)
            {
                try
                {
                    Write(new RpcEvent
                    {
                        Event = "$BridgeEventError",
                        Args = new object[]
                        {
                            new Dictionary<string, object>
                            {
                                ["Event"] = eventName,
                                ["Error"] = ex.Message,
                                ["ErrorType"] = ex.GetType().FullName
                            }
                        }
                    });
                }
                catch
                {
                    // Never let bridge serialization errors escape into the Mitel event callback.
                }
            }
        }

        private void Write(object message)
        {
            lock (_writeLock)
            {
                _writer.WriteLine(_json.Serialize(message));
            }
        }
    }

    internal sealed class ReferenceEqualityComparer : IEqualityComparer<object>
    {
        public static readonly ReferenceEqualityComparer Instance = new ReferenceEqualityComparer();

        private ReferenceEqualityComparer()
        {
        }

        public new bool Equals(object x, object y)
        {
            return ReferenceEquals(x, y);
        }

        public int GetHashCode(object obj)
        {
            return System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(obj);
        }
    }
}
