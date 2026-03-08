using Shyryi.Essentials.Interfaces;
using System.Linq.Expressions;
using System.Reflection;

namespace Shyryi.Essentials.Entities.ConfigMappers;

public abstract class ConfigMapperBase<TResult> :
    IConfigurableMapper<TResult>
{
    public static readonly (string MemberName, Type OtherType)[] DefaultIgnoredMembers =
    [
    ];

    public ICollection<(string MemberName, Type OtherType)> IgnoredMembers { get; set; }

    public IDictionary<(string MemberName, Type OtherType), Func<object, object>> MemberMappings { get; set; }

    public bool UseAutoMapping { get; set; } = true;

    public ConfigMapperBase()
    {
        IgnoredMembers = DefaultIgnoredMembers.ToList();
        MemberMappings = new Dictionary<(string MemberName, Type OtherType), Func<object, object>>();
    }

    public virtual IConfigurableMapper<TResult>.IMemberState<TMember> Property<TMember>(Expression<Func<TResult, TMember>> expression)
    {
        var memberExpression = expression.Body as MemberExpression;

        if (memberExpression is null)
        {
            throw new ArgumentException("Expression must be a member expression.", nameof(expression));
        }

        if (memberExpression.Member.MemberType != MemberTypes.Property)
        {
            throw new ArgumentException("Expression must target a property.", nameof(expression));
        }

        var memberName = memberExpression.Member.Name;

        return new MemberState<TMember>(this, memberName);
    }

    public virtual IConfigurableMapper<TResult>.IMemberState<TMember> Field<TMember>(Expression<Func<TResult, TMember>> expression)
    {
        var memberExpression = expression.Body as MemberExpression;

        if (memberExpression is null)
        {
            throw new ArgumentException("Expression must be a member expression.", nameof(expression));
        }

        if (memberExpression.Member.MemberType != MemberTypes.Field)
        {
            throw new ArgumentException("Expression must target a field.", nameof(expression));
        }

        var memberName = memberExpression.Member.Name;

        return new MemberState<TMember>(this, memberName);
    }

    public virtual IConfigurableMapper<TResult>.IMemberState<TMember> Member<TMember>(Expression<Func<TResult, TMember>> expression)
    {
        var memberExpression = expression.Body as MemberExpression;

        if (memberExpression is null)
        {
            throw new ArgumentException("Expression must be a member expression.", nameof(expression));
        }

        if (memberExpression.Member.MemberType is not MemberTypes.Property and MemberTypes.Field)
        {
            throw new ArgumentException("Expression must target a field or property.", nameof(expression));
        }

        var memberName = memberExpression.Member.Name;

        return new MemberState<TMember>(this, memberName);
    }

    public abstract TResult Map<TOther>(TOther other)
        where TOther : new();

    public class MemberState<TMember> :
        IConfigurableMapper<TResult>.IMemberState<TMember>
    {
        private readonly ConfigMapperBase<TResult> _mapper;
        private readonly string _memberName;

        public MemberState(ConfigMapperBase<TResult> mapper, string memberName)
        {
            _mapper = mapper;
            _memberName = memberName;
        }

        public virtual bool CheckAutoMapped<TOther>()
        {
            var otherType = typeof(TOther);

            if (_mapper.IgnoredMembers.Contains((_memberName, otherType)))
            {
                return false;
            }

            if (_mapper.MemberMappings.ContainsKey((_memberName, otherType)))
            {
                return false;
            }

            var mappedMember = typeof(TResult).GetMember(_memberName);
            var otherMember = typeof(TOther).GetMember(_memberName);

            if (mappedMember is null || otherMember is null)
            {
                return false;
            }

            if (!otherMember.GetType().IsAssignableTo(mappedMember.GetType()))
            {
                return false;
            }

            return true;
        }

        public virtual void Set<TOther>(Func<TOther, TMember> func)
        {
            var otherType = typeof(TOther);

            if (_mapper.MemberMappings.ContainsKey((_memberName, otherType)))
            {
                _mapper.MemberMappings.Remove((_memberName, otherType));
            }

            var pair = new KeyValuePair<(string MemberName, Type OtherType), Func<object, object>>((_memberName, otherType), obj =>
            {
                var value = func((TOther)obj);

                return value!;
            });

            _mapper.MemberMappings.Add(pair);
            _mapper.IgnoredMembers.Remove((_memberName, otherType));
        }

        public virtual void Ignore<TOther>()
        {
            var otherType = typeof(TOther);

            if (_mapper.IgnoredMembers.Contains((_memberName, otherType!)))
            {
                _mapper.IgnoredMembers.Remove((_memberName, otherType));
            }

            _mapper.IgnoredMembers.Add((_memberName, otherType));
            _mapper.MemberMappings.Remove((_memberName, otherType));
        }
    }
}