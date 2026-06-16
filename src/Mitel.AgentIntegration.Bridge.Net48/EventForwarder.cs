using System;
using System.Linq;
using System.Linq.Expressions;

namespace Mitel.AgentIntegration.Bridge.Net48
{
    internal static class EventForwarder
    {
        public static Delegate Create(Type delegateType, string eventName, Action<string, object[]> publish)
        {
            var invoke = delegateType.GetMethod("Invoke");
            var parameters = invoke.GetParameters()
                .Select(p => Expression.Parameter(p.ParameterType, p.Name))
                .ToArray();

            var args = Expression.NewArrayInit(
                typeof(object),
                parameters.Select(p => Expression.Convert(p, typeof(object))));

            var body = Expression.Call(
                Expression.Constant(publish),
                publish.GetType().GetMethod("Invoke"),
                Expression.Constant(eventName),
                args);

            return Expression.Lambda(delegateType, body, parameters).Compile();
        }
    }
}
