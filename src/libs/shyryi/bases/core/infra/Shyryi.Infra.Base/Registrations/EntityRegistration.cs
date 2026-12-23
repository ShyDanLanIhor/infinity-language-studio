using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Shyryi.App.Base.IRepos;
using Shyryi.App.Base.IServices;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Extras.Mediator.Utils;
using Shyryi.Shared.Base.Enums;
using Shyryi.Infra.Base.Handlers.Entities;
using Shyryi.Infra.Base.Handlers.Infos;
using Shyryi.Infra.Base.IServices;
using Shyryi.Infra.Base.Repos;
using Shyryi.Infra.Base.Services;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.Infra.Base.Registrations;

internal interface IEntityRegistration
{
    public Type DtoType { get; }

    public void Apply(IServiceCollection services);
}

public class EntityRegistration<TContext, TEntity, TDto, TId> :
    IEntityRegistration
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IIdentifiable<TId>
    where TDto : class
    where TId : notnull
{
    private readonly EntityAccess _access;

    private Type? _infoHandlerType;
    private Type? _infoRepoType;
    private Type? _repoType;
    private Type _injectionType = typeof(InjectionService<TEntity, TDto>);

    internal EntityRegistration(EntityAccess access)
    {
        _access = access;
    }

    Type IEntityRegistration.DtoType => typeof(TDto);

    public EntityRegistration<TContext, TEntity, TDto, TId> WithIdInfo()
        => WithInfo("IdInfo", typeof(IdEntityInfoHandler<,,,>), typeof(IdEntityRepo<,,>));

    public EntityRegistration<TContext, TEntity, TDto, TId> WithNamedIdInfo()
        => WithInfo("NamedIdInfo", typeof(NamedIdEntityInfoHandler<,,,>), typeof(NamedIdEntityRepo<,,>));

    public EntityRegistration<TContext, TEntity, TDto, TId> WithNamableIdInfo()
        => WithInfo("NamableIdInfo", typeof(NamableIdEntityInfoHandler<,,,>), typeof(NamableIdEntityRepo<,,>));

    public EntityRegistration<TContext, TEntity, TDto, TId> WithPersonNamingIdInfo()
        => WithInfo("PersonNamingIdInfo", typeof(PersonNamingIdEntityInfoHandler<,,,>), typeof(PersonNamingIdEntityRepo<,,>));

    public EntityRegistration<TContext, TEntity, TDto, TId> WithProvidedNameIdInfo()
        => WithInfo("ProvidedNameIdInfo", typeof(ProvidedNameIdEntityInfoHandler<,,,>), typeof(ProvidedNameIdEntityRepo<,,>));

    public EntityRegistration<TContext, TEntity, TDto, TId> WithEnumedIdInfo<TEnum>()
        where TEnum : Enum
        => WithInfo("EnumedIdInfo", typeof(EnumedIdEntityInfoHandler<,,,,>), typeof(EnumedIdEntityRepo<,,,>), typeof(TEnum));

    public EntityRegistration<TContext, TEntity, TDto, TId> WithNamedEnumedIdInfo<TEnum>()
        where TEnum : Enum
        => WithInfo("NamedEnumedIdInfo", typeof(NamedEnumedIdEntityInfoHandler<,,,,>), typeof(NamedEnumedIdEntityRepo<,,,>), typeof(TEnum));

    public EntityRegistration<TContext, TEntity, TDto, TId> WithProvidedNameEnumedIdInfo<TEnum>()
        where TEnum : Enum
        => WithInfo("ProvidedNameEnumedIdInfo", typeof(ProvidedNameEnumedIdEntityInfoHandler<,,,,>), typeof(ProvidedNameEnumedIdEntityRepo<,,,>), typeof(TEnum));

    // Replaces the repo of the info kind for every handler of this entity (e.g. to change QueryEntities).
    public EntityRegistration<TContext, TEntity, TDto, TId> UseRepo<TRepo>()
        where TRepo : class, IRepoBase<TContext>
    {
        _repoType = typeof(TRepo);

        return this;
    }

    public EntityRegistration<TContext, TEntity, TDto, TId> UseInjection<TInjection>()
        where TInjection : class, IInjectionService<TEntity, TDto>
    {
        _injectionType = typeof(TInjection);

        return this;
    }

    private EntityRegistration<TContext, TEntity, TDto, TId> WithInfo(string infoKind, Type openHandlerType, Type openRepoType, Type? enumType = null)
    {
        if (_infoHandlerType is not null) throw new InvalidOperationException($"Entity '{typeof(TEntity).Name}' already has an info kind; only one is allowed.");

        Type[] handlerArguments = enumType is null
                                ? [typeof(TContext), typeof(TEntity), typeof(TDto), typeof(TId)]
                                : [typeof(TContext), typeof(TEntity), typeof(TDto), typeof(TId), enumType];
        Type[] repoArguments = enumType is null
                             ? [typeof(TContext), typeof(TEntity), typeof(TId)]
                             : [typeof(TContext), typeof(TEntity), typeof(TId), enumType];

        try
        {
            _infoHandlerType = openHandlerType.MakeGenericType(handlerArguments);
            _infoRepoType = openRepoType.MakeGenericType(repoArguments);
        }
        catch (ArgumentException ex)
        {
            throw new InvalidOperationException($"Entity '{typeof(TEntity).Name}' cannot be registered with {infoKind}: {ex.Message}", ex);
        }

        return this;
    }

    private IEnumerable<Type> GetHandlerTypes()
    {
        var openHandlerTypes = new List<Type>
        {
            typeof(RetrieveAllHandler<,,,>),
            typeof(RetrieveAsIdsAllHandler<,,,>),
            typeof(RetrieveByIdsHandler<,,,>),
            typeof(RetrieveByIdHandler<,,,>),
        };

        if (_access >= EntityAccess.AppendOnly)
        {
            openHandlerTypes.Add(typeof(CreateHandler<,,,>));
        }

        if (_access >= EntityAccess.Crud)
        {
            openHandlerTypes.Add(typeof(UpdateHandler<,,,>));
            openHandlerTypes.Add(typeof(CreateOrUpdateHandler<,,,>));
            openHandlerTypes.Add(typeof(DeleteByIdHandler<,,,>));
            openHandlerTypes.Add(typeof(PatchHandler<,,,>));
        }

        foreach (var openHandlerType in openHandlerTypes)
        {
            Type handlerType;
            try
            {
                handlerType = openHandlerType.MakeGenericType(typeof(TContext), typeof(TEntity), typeof(TDto), typeof(TId));
            }
            catch (ArgumentException ex)
            {
                throw new InvalidOperationException($"Entity '{typeof(TEntity).Name}' cannot be registered with {_access} access: DTO '{typeof(TDto).Name}' does not satisfy {openHandlerType.Name}. {ex.Message}", ex);
            }

            yield return handlerType;
        }

        if (_infoHandlerType is not null) yield return _infoHandlerType;
    }

    void IEntityRegistration.Apply(IServiceCollection services)
    {
        var repoType = _repoType ?? _infoRepoType ?? typeof(EntityRepo<TContext, TEntity, TId>);

        services.TryAddScoped(repoType);

        // Every handler depends only on the narrow repo interfaces it uses; all of them resolve to the one repo of the entity.
        var repoServiceTypes = repoType.GetInterfaces()
                                       .Where(interfaceType => interfaceType.IsAssignableTo(typeof(IRepoBase<TContext>))
                                                            && interfaceType.GetGenericArguments().Contains(typeof(TEntity)));
        foreach (var repoServiceType in repoServiceTypes)
        {
            services.TryAdd(ServiceDescriptor.Scoped(repoServiceType, serviceProvider => serviceProvider.GetRequiredService(repoType)));
        }

        foreach (var handlerType in GetHandlerTypes())
        {
            var repoDependencyTypes = handlerType.GetConstructors()
                                                 .SelectMany(constructor => constructor.GetParameters())
                                                 .Select(parameter => parameter.ParameterType)
                                                 .Where(parameterType => parameterType.IsAssignableTo(typeof(IRepoBase<TContext>)));
            foreach (var repoDependencyType in repoDependencyTypes)
            {
                if (!repoDependencyType.IsAssignableFrom(repoType))
                {
                    throw new InvalidOperationException($"Repo '{repoType.Name}' of entity '{typeof(TEntity).Name}' does not implement '{repoDependencyType}' required by '{handlerType.Name}'.");
                }
            }

            // TryAdd keeps a handler that was already registered for the request (e.g. a derived one found by assembly scan).
            foreach (var handlerServiceType in MediatorUtil.GetRequestHandlerInterfaces(handlerType))
            {
                services.TryAddScoped(handlerServiceType, handlerType);
            }
        }

        services.TryAddScoped(typeof(IInjectionService<TEntity, TDto>), _injectionType);
        services.TryAddScoped<IEntityValidator<TEntity>, EntityValidator<TContext, TEntity>>();
    }
}
