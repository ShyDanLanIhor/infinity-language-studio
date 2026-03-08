using Castle.DynamicProxy;
using Shyryi.Essentials.Enums;
using System.Linq.Expressions;
using System.Reflection;

namespace Shyryi.App.Base.Interceptors;

public abstract class ObjectInterceptorBase<TObject, TInterceptorState> :
    IInterceptor
    where TInterceptorState : ObjectProxyInterceptorState, new()
{
    private Dictionary<string, Action<IInvocation>> _actionsByMemberName = new Dictionary<string, Action<IInvocation>>();
    private Dictionary<(PropertyMethod PropertyMethod, Type TargetType), Action<IInvocation>> _propActionsByTargetType = new Dictionary<(PropertyMethod PropertyMethod, Type TargetType), Action<IInvocation>>();
    private Dictionary<PropertyMethod, Action<IInvocation>> _propActionsByMethod = new Dictionary<PropertyMethod, Action<IInvocation>>();
    private Action<IInvocation>? _actionOnMethod = null;

    public Configuration Config { get; }
    public TInterceptorState State { get; }

    public ObjectInterceptorBase(Action<Configuration> configAction = null!, TInterceptorState state = null!)
    {
        State = state ?? new TInterceptorState();
        Config = new Configuration(this, State);

        configAction?.Invoke(Config);
    }

    public void Intercept(IInvocation invocation)
    {
        var method = invocation.Method;

        // ----------------------------
        // 1. Перевірка: чи є конкретний хендлер за іменем
        // ----------------------------
        if (_actionsByMemberName.TryGetValue(method.Name, out var memberAction))
        {
            memberAction(invocation);
            return;
        }

        // ----------------------------
        // 2. Визначення, чи це Getter/Setter
        // ----------------------------
        var isGetter = method.IsSpecialName && method.Name.StartsWith("get_", StringComparison.Ordinal);
        var isSetter = method.IsSpecialName && method.Name.StartsWith("set_", StringComparison.Ordinal);

        PropertyMethod? propMethod = null;
        if (isGetter) propMethod = PropertyMethod.Getter;
        if (isSetter) propMethod = PropertyMethod.Setter;

        // ----------------------------
        // 3. Якщо це властивість — шукаємо специфічні хендлери
        // ----------------------------
        if (propMethod != null)
        {
            var pm = propMethod.Value;
            var propertyType = isGetter
                ? method.ReturnType
                : method.GetParameters().First().ParameterType;

            // 3.1. Перевірка PropertyAssignableTo<type>
            var match = _propActionsByTargetType
                .Where(x =>
                    x.Key.PropertyMethod == pm &&
                    x.Key.TargetType.IsAssignableFrom(propertyType))
                .Select(x => x.Value)
                .FirstOrDefault();

            if (match != null)
            {
                match(invocation);
                return;
            }

            // 3.2. Перевірка AnyProperty().OnGet/OnSet
            if (_propActionsByMethod.TryGetValue(pm, out var anyPropAction))
            {
                anyPropAction(invocation);
                return;
            }
        }

        // ----------------------------
        // 4. Метод: перевірка OnAnyMethod
        // ----------------------------
        if (_actionOnMethod != null)
        {
            _actionOnMethod(invocation);
            return;
        }

        // ----------------------------
        // 5. За замовчуванням просто Proceed()
        // ----------------------------
        invocation.Proceed();
    }


    public sealed class Configuration
    {
        private ObjectInterceptorBase<TObject, TInterceptorState> _injector;
        private TInterceptorState _state;

        public Configuration(ObjectInterceptorBase<TObject, TInterceptorState> injector, TInterceptorState state)
        {
            _injector = injector;
            _state = state;
        }

        public AnyPropertyConfiguringState AnyProperty()
            => new AnyPropertyConfiguringState();

        public readonly struct AnyPropertyConfiguringState
        {
            public readonly Configuration Config { get; }

            public AnyPropertyConfiguringState(Configuration config)
            {
                Config = config;
            }

            public AnyPropertyConfiguringState OnGet(Action<ObjectProxyInterceptorAnyPropertyState> action)
            {
                Config._injector._propActionsByMethod[PropertyMethod.Getter] = invocation =>
                {
                    var propState = new ObjectProxyInterceptorAnyPropertyState(invocation);
                    action(propState);
                };
                return this;
            }

            public AnyPropertyConfiguringState OnSet(Action<ObjectProxyInterceptorAnyPropertyState> action)
            {
                Config._injector._propActionsByMethod[PropertyMethod.Setter] = invocation =>
                {
                    var propState = new ObjectProxyInterceptorAnyPropertyState(invocation);
                    action(propState);
                };
                return this;
            }
        }

        public PropertyOfTypeConfiguringState<TProperty> PropertyAssignableTo<TProperty>()
            => new PropertyOfTypeConfiguringState<TProperty>(_injector.Config);

        public readonly struct PropertyOfTypeConfiguringState<TProperty>
        {
            public readonly Configuration Config { get; }

            public PropertyOfTypeConfiguringState(Configuration config)
            {
                Config = config;
            }

            public PropertyOfTypeConfiguringState<TProperty> OnGet(Action<ObjectProxyInterceptorPropertyOfTypeState<TProperty>> action)
            {
                Config._injector._propActionsByTargetType[(PropertyMethod.Getter, typeof(TProperty))] = invocation =>
                {
                    var propState = new ObjectProxyInterceptorPropertyOfTypeState<TProperty>(invocation);

                    action(propState);
                };

                return this;
            }

            public PropertyOfTypeConfiguringState<TProperty> OnSet(Action<ObjectProxyInterceptorPropertyOfTypeState<TProperty>> action)
            {
                Config._injector._propActionsByTargetType[(PropertyMethod.Setter, typeof(TProperty))] = invocation =>
                {
                    var propState = new ObjectProxyInterceptorPropertyOfTypeState<TProperty>(invocation);

                    action(propState);
                };
                return this;
            }
        }

        public PropertyConfiguringState<TProperty> Property<TProperty>(Expression<Func<TObject, TProperty>> propExp)
        {
            var memberExp = propExp.Body as MemberExpression;
            if (memberExp is null) throw new ArgumentException("Expression must be a property access", nameof(propExp));

            var property = memberExp.Member;

            return new PropertyConfiguringState<TProperty>(_injector.Config, property);
        }

        public readonly struct PropertyConfiguringState<TProperty>
        {
            public readonly Configuration Config { get; }
            public readonly MemberInfo MethodInfo { get; }

            public PropertyConfiguringState(Configuration config, MemberInfo property)
            {
                Config = config;
                MethodInfo = property;
            }

            public PropertyConfiguringState<TProperty> OnGet(Action<ObjectProxyInterceptorPropertyState<TProperty>> action)
            {
                Config._injector._actionsByMemberName[MethodInfo.Name] = invocation =>
                {
                    var propState = new ObjectProxyInterceptorPropertyState<TProperty>(invocation);

                    action(propState);
                };

                return this;
            }

            public PropertyConfiguringState<TProperty> OnSet(Action<ObjectProxyInterceptorPropertyState<TProperty>> action)
            {
                Config._injector._actionsByMemberName[MethodInfo.Name] = invocation =>
                {
                    var propState = new ObjectProxyInterceptorPropertyState<TProperty>(invocation);

                    action(propState);
                };
                return this;
            }
        }

        public void OnAnyMethod(Action<ObjectProxyInterceptorAnyMethodState> action)
        {
            _injector._actionOnMethod = invocation =>
            {
                var methodState = new ObjectProxyInterceptorAnyMethodState(invocation);

                action(methodState);
            };
        }

        public MethodConfiguringState Method<TProperty>(Expression<Action<TObject>> propExp)
        {
            var memberExp = propExp.Body as MemberExpression;
            if (memberExp is null) throw new ArgumentException("Expression must be a method access", nameof(propExp));

            var method = memberExp.Member;

            return new MethodConfiguringState(_injector.Config, method);
        }

        public readonly struct MethodConfiguringState
        {
            public readonly Configuration Config { get; }
            public readonly MemberInfo MethodInfo { get; }

            public MethodConfiguringState(Configuration config, MemberInfo methodInfo)
            {
                Config = config;
                MethodInfo = methodInfo;
            }

            public MethodConfiguringState OnInvoke(Action<ObjectProxyInterceptorMethodState> action)
            {
                Config._injector._actionsByMemberName[MethodInfo.Name] = invocation =>
                {
                    var methodState = new ObjectProxyInterceptorMethodState(invocation);

                    action(methodState);
                };

                return this;
            }
        }
    }
}

public readonly struct ObjectProxyInterceptorAnyPropertyState
{
    public IInvocation Invocation { get; }

    public ObjectProxyInterceptorAnyPropertyState(IInvocation invocation)
    {
        Invocation = invocation;
    }

    public void Proceed() => Invocation.Proceed();
}

public readonly struct ObjectProxyInterceptorPropertyOfTypeState<TProperty>
{
    public IInvocation Invocation { get; }

    public ObjectProxyInterceptorPropertyOfTypeState(IInvocation invocation)
    {
        Invocation = invocation;
    }

    public void Proceed() => Invocation.Proceed();
}

public readonly struct ObjectProxyInterceptorPropertyState<TProperty>
{
    public IInvocation Invocation { get; }

    public ObjectProxyInterceptorPropertyState(IInvocation invocation)
    {
        Invocation = invocation;
    }

    public TProperty? Value => (TProperty?)Invocation.ReturnValue;

    public void Proceed() => Invocation.Proceed();
}

public readonly struct ObjectProxyInterceptorMethodState
{
    public IInvocation Invocation { get; }

    public ObjectProxyInterceptorMethodState(IInvocation invocation)
    {
        Invocation = invocation;
    }

    public void Proceed() => Invocation.Proceed();
}

public readonly struct ObjectProxyInterceptorAnyMethodState
{
    public IInvocation Invocation { get; }

    public ObjectProxyInterceptorAnyMethodState(IInvocation invocation)
    {
        Invocation = invocation;
    }

    public void Proceed() => Invocation.Proceed();
}


public class ObjectProxyInterceptorState
{
}
