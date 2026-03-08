
type ID = number;

/** --- Entity & Model Interfaces --- */
export interface IPersonNamingIdInfo<TId> {
  id: TId;
  nickname?: string;
  prefix?: string;
  firstName?: string;
  middleName?: string;
  lastName?: string;
  patronymicName?: string;
  maidenName?: string;
  suffix?: string;
}

export interface UserEntity {
  id: ID;
  person?: IPersonNamingIdInfo<ID>;
  username?: string;
  email: string;
  confirmed: boolean;
  role?: { id: ID; name: string }; // Додано для Strapi populate
}

export interface UserModel {
  id: string;
  person?: IPersonNamingIdInfo<string>;
  userName?: string;
  email?: string;
  emailConfirmed: boolean;
  isRolesLoaded: boolean;
  roles: string[];
}

export class UserConverter {
  static toModel(entity: UserEntity): UserModel {
    return {
      id: String(entity.id),
      person: entity.person ? { ...entity.person, id: String(entity.person.id) } : undefined,
      userName: entity.username,
      email: entity.email,
      emailConfirmed: entity.confirmed,
      isRolesLoaded: !!entity.role,
      roles: entity.role ? [entity.role.name] : [],
    };
  }

  static toEntity(model: UserModel): UserEntity {
    return {
      id: Number(model.id),
      person: model.person ? { ...model.person, id: Number(model.person.id) } : undefined,
      username: model.userName,
      email: model.email,
      confirmed: model.emailConfirmed,
      role: model.roles?.[0] ? { id: 0, name: model.roles[0] } : undefined, // id треба підставити коректно
    };
  }
}

/** --- Validation --- */
function validateEntity(entity: UserEntity): string[] {
  const errors: string[] = [];
  if (!entity.username) errors.push('username is required');
  if (!entity.email) errors.push('email is required');
  return errors;
}

/** --- Standard API Response Helpers --- */
function SuccessOutcome(message: string | null = null) {
  return { status: 1, message };
}

function SuccessResult(value: any, message: string | null = null) {
  return { status: 1, value, message };
}

function FailureOutcome(message: string | null = null) {
  return { status: 2, message };
}

function FailureResult(value: any, message: string | null = null) {
  return { status: 2, value, message };
}

/** --- Strapi Controller --- */
export default {
  async retrieveAll(ctx) {

const users = await strapi.entityService.findMany('plugin::users-permissions.user', {
  populate: { person: true, role: true },
}) as unknown as UserEntity & { role?: { name: string } }[];

    const dtos = users.map(UserConverter.toModel);

    ctx.response.status = 200;
    ctx.response.body = SuccessResult(dtos);
  },

  async retrieveByIds(ctx) {
    const ids = ctx.request.body?.ids;

    if (!ids || !Array.isArray(ids)) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('Ids are required and must be an array');
      return;
    }

    try {
const users = await strapi.entityService.findMany('plugin::users-permissions.user', {
  populate: { person: true, role: true },
}) as unknown as UserEntity & { role?: { name: string } }[];


      const dtos = users.map(UserConverter.toModel);

      ctx.response.status = 200;
      ctx.response.body = SuccessResult(dtos);
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },

  async retrieveById(ctx) {
const rawId = ctx.request.body?.id;
const id = Number(rawId);

if (!rawId || !id || Number.isNaN(id)) {
  ctx.response.status = 400;
  ctx.response.body = FailureOutcome("Valid numeric id is required");
  return;
}

const filterId = id as ID;

    try {
const user = await strapi.db.query('plugin::users-permissions.user').findOne({ where: { id: filterId }, populate: { person: true, role: true } }) as unknown as UserEntity & { role?: { name: string } };

      if (!user) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`User not found by id = ${rawId}`);
        return;
      }

      const dto = UserConverter.toModel(user);

      ctx.response.status = 200;
      ctx.response.body = SuccessResult(dto);
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },

  async create(ctx) {
    const dto = ctx.request.body?.data;

    if (!dto) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('DTO data is required');
      return;
    }

    const entityData = UserConverter.toEntity(dto);
          const entityDataForStrapi = {
  username: entityData.username ?? '',
  email: entityData.email ?? '',
  confirmed: entityData.confirmed ?? false,
  person: entityData.person ? { id: entityData.person.id }  : undefined,
  role: entityData.role ? { id: entityData.role.id } : undefined,
};

    const validationErrors = validateEntity(entityData);
    if (validationErrors.length > 0) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome(`Validation failed: ${validationErrors.join(', ')}`);
      return;
    }

    try {
      const createdEntity = await strapi.entityService.create('plugin::users-permissions.user', {
        data: entityDataForStrapi,
        populate: { person: true },
      }) as unknown as UserEntity;

      const model = UserConverter.toModel(createdEntity);

      ctx.response.status = 201;
      ctx.response.body = SuccessResult(model, 'User created successfully');
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },

  async update(ctx) {
    const dto = ctx.request.body?.data;

    if (!dto || !dto.id) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('DTO with valid id is required');
      return;
    }

    try {
      const existingEntity = await strapi.db
        .query('plugin::users-permissions.user')
        .findOne({ where: { id: dto.id }, populate: { person: true } }) as unknown as UserEntity;

      if (!existingEntity) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`User not found by id = ${dto.id}`);
        return;
      }

      const updatedData = { ...dto };
      delete updatedData.id;

      const validationErrors = validateEntity(updatedData);
      if (validationErrors.length > 0) {
        ctx.response.status = 400;
        ctx.response.body = FailureOutcome(`Validation failed: ${validationErrors.join(', ')}`);
        return;
      }

      const updatedEntity = await strapi.entityService.update('plugin::users-permissions.user', dto.id, {
        data: updatedData,
        populate: { person: true },
      }) as unknown as UserEntity;

      const model = UserConverter.toModel(updatedEntity);

      ctx.response.status = 200;
      ctx.response.body = SuccessResult(model, 'User updated successfully');
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },

  async deleteById(ctx) {
const rawId = ctx.request.body?.id;
const id = Number(rawId);

if (!rawId || !id || Number.isNaN(id)) {
  ctx.response.status = 400;
  ctx.response.body = FailureOutcome("Valid numeric id is required");
  return;
}
    try {
      const entity = await strapi.db
        .query('plugin::users-permissions.user')
        .findOne({ where: { id } });

      if (!entity) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`User with id '${id}' not found`);
        return;
      }
      
      const filterId = id as ID;

    await strapi.db
      .query('plugin::users-permissions.user')
      .delete({ where: { id: filterId } });

      ctx.response.status = 200;
      ctx.response.body = SuccessOutcome(`User with id '${id}' deleted successfully`);
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },
};

