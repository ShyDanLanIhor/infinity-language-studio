/**
 * person controller
 */

type ID = number;
type DocumentID = string;
type DateTimeValue = string;

/** --- Entity Interfaces --- */
export interface PersonEntity {
  id: ID;
  documentId: DocumentID;
  locale?: string;
  createdAt?: DateTimeValue;
  firstName?: string;
  lastName?: string;
  maidenName?: string;
  middleName?: string;
  nickname?: string;
  patronymicName?: string;
  prefix?: string;
  publishedAt?: DateTimeValue;
  suffix?: string;
  updatedAt?: DateTimeValue;
  user?: { id: ID } | null;
}

export interface INamedIdInfo {
  id: string;
  name: string;
}

/** --- Model Interfaces --- */
export interface IPersonModel {
  id: string;
  nickname?: string;
  prefix?: string;
  firstName?: string;
  middleName?: string;
  lastName?: string;
  patronymicName?: string;
  maidenName?: string;
  suffix?: string;
  fullName: string;
}

export interface IAppPersonModel extends IPersonModel {
  user?: INamedIdInfo;
  userId: string;
}

/** --- Converters --- */
export class NamedIdInfo implements INamedIdInfo {
  id: string;
  name: string;

  constructor(data: INamedIdInfo) {
    this.id = data.id;
    this.name = data.name;
  }

  static fromEntity(entity: { id: ID, name?: string }): NamedIdInfo {
    return new NamedIdInfo({ id: String(entity.id), name: entity.name ?? '' });
  }

  toEntity(): { id: ID; name?: string } {
    return { id: Number(this.id), name: this.name };
  }
}

export class PersonConverter {
  static toModel(entity: PersonEntity): IPersonModel {
    return {
      id: String(entity.id),
      nickname: entity.nickname,
      prefix: entity.prefix,
      firstName: entity.firstName,
      middleName: entity.middleName,
      lastName: entity.lastName,
      patronymicName: entity.patronymicName,
      maidenName: entity.maidenName,
      suffix: entity.suffix,
      get fullName() {
        let fullName = `${this.lastName ?? ''} ${this.firstName ?? ''}`.trim();
        if (this.patronymicName) fullName += ` ${this.patronymicName}`;
        return fullName;
      },
    };
  }

  static toAppModel(entity: PersonEntity): IAppPersonModel {
    const model: IAppPersonModel = {
      ...PersonConverter.toModel(entity),
      userId: entity.user ? String(entity.user.id) : '',
      user: entity.user ? NamedIdInfo.fromEntity(entity.user) : undefined,
    };
    return model;
  } 

  static toEntity(model: IPersonModel | IAppPersonModel): PersonEntity {
    return {
      id: Number(model.id) || undefined,
      nickname: model.nickname,
      prefix: model.prefix,
      firstName: model.firstName,
      middleName: model.middleName,
      lastName: model.lastName,
      patronymicName: model.patronymicName,
      maidenName: model.maidenName,
      suffix: model.suffix,
      user: 'userId' in model && model.userId ? { id: Number(model.userId) } : undefined,
      documentId: '', // якщо потрібно, задайте дефолт або мапінг
    };
  }
}

function validateEntity(entity: any): string[] {
  const errors: string[] = [];
  if (!entity.firstName) errors.push('firstName is required');
  if (!entity.lastName) errors.push('lastName is required');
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
import { factories } from '@strapi/strapi';

export default factories.createCoreController('api::person.person', ({ strapi }) => ({
  async retrieveAll(ctx) {
    const persons = await strapi.entityService.findMany('api::person.person', {
      populate: { user: true },
    }) as unknown as PersonEntity[];

    const dtos = persons.map(PersonConverter.toModel);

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
      const persons = await strapi.entityService.findMany('api::person.person', {
        filters: { id: { $in: ids } },
        populate: { user: true },
      }) as unknown as PersonEntity[];

      const dtos = persons.map(PersonConverter.toModel);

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

    try {
      const person = await strapi.db.query('api::person.person').findOne({ where: { id }, populate: { user: true } }) as unknown as PersonEntity | null;

      if (!person) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`Person was not found by id = ${id}`);
        return;
      }

      const dto = PersonConverter.toModel(person);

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

    // Конвертуємо DTO у сутність Strapi
    const entityData = PersonConverter.toEntity(dto);

    // Тут можна додати кастомну валідацію
    const validationErrors = validateEntity(entityData);
    if (validationErrors.length > 0) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome(`Validation failed: ${validationErrors.join(', ')}`);
      return;
    }

    try {
      // Створюємо запис у Strapi
      const createdEntity = await strapi.entityService.create('api::person.person', {
        data: entityData,
        populate: { user: true },
      }) as unknown as PersonEntity;

      const model = PersonConverter.toModel(createdEntity);

      ctx.response.status = 201;
      ctx.response.body = SuccessResult(model, 'Entity created successfully');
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
      // Знайти існуючу сутність
      const existingEntity = await strapi.db
        .query('api::person.person')
        .findOne({ where: { id: dto.id }, populate: { user: true } }) as unknown as any;

      if (!existingEntity) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`Entity not found by id = ${dto.id}`);
        return;
      }

      // Інжектимо поля з DTO у сутність (окрім id)
      const updatedData = { ...dto };
      delete updatedData.id; // id не оновлюємо

      // Кастомна валідація перед оновленням
      const validationErrors = validateEntity(updatedData);
      if (validationErrors.length > 0) {
        ctx.response.status = 400;
        ctx.response.body = FailureOutcome(`Validation failed: ${validationErrors.join(', ')}`);
        return;
      }

      // Оновлюємо через Strapi
      const updatedEntity = await strapi.entityService.update('api::person.person', dto.id, {
        data: updatedData,
        populate: { user: true },
      }) as unknown as PersonEntity;

      const model = PersonConverter.toModel(updatedEntity);

      ctx.response.status = 200;
      ctx.response.body = SuccessResult(model, 'Entity updated successfully');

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
      // Перевіряємо, чи існує сутність
      const entity = await strapi.db
        .query('api::person.person')
        .findOne({ where: { id } });

      if (!entity) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`Entity with id '${id}' not found`);
        return;
      }

      const filterId = id as ID;

    await strapi.db
      .query('api::person.person')
      .delete({ where: { id: filterId } });

      ctx.response.status = 200;
      ctx.response.body = SuccessOutcome(`Entity with id '${id}' deleted successfully`);
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },












    async retrieveAllApp(ctx) {
    const persons = await strapi.entityService.findMany('api::person.person', {
      populate: { user: true },
    }) as unknown as PersonEntity[];

    const dtos = persons.map(PersonConverter.toAppModel);

    ctx.response.status = 200;
    ctx.response.body = SuccessResult(dtos);
  },

  async retrieveByIdsApp(ctx) {
    const ids = ctx.request.body?.ids;

    if (!ids || !Array.isArray(ids)) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('Ids are required and must be an array');
      return;
    }

    try {
      const persons = await strapi.entityService.findMany('api::person.person', {
        filters: { id: { $in: ids } },
        populate: { user: true },
      }) as unknown as PersonEntity[];

      const dtos = persons.map(PersonConverter.toAppModel);

      ctx.response.status = 200;
      ctx.response.body = SuccessResult(dtos);
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },

  async retrieveByIdApp(ctx) {
const rawId = ctx.request.body?.id;
const id = Number(rawId);

if (!rawId || !id || Number.isNaN(id)) {
  ctx.response.status = 400;
  ctx.response.body = FailureOutcome("Valid numeric id is required");
  return;
}

const filterId = id as ID;

    try {
      const person = await strapi.db
        .query('api::person.person')
        .findOne({ where: { id: filterId }, populate: { user: true } }) as unknown as PersonEntity | null;

      if (!person) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`Person was not found by id = ${rawId}`);
        return;
      }

      const dto = PersonConverter.toAppModel(person);

      ctx.response.status = 200;
      ctx.response.body = SuccessResult(dto);
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },

  async createApp(ctx) {
    const dto = ctx.request.body?.data;

    if (!dto) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('DTO data is required');
      return;
    }

    const entityData = PersonConverter.toEntity(dto);
    const validationErrors = validateEntity(entityData);
    if (validationErrors.length > 0) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome(`Validation failed: ${validationErrors.join(', ')}`);
      return;
    }

    try {
      const createdEntity = await strapi.entityService.create('api::person.person', {
        data: entityData,
        populate: { user: true },
      }) as unknown as PersonEntity;

      const model = PersonConverter.toAppModel(createdEntity);

      ctx.response.status = 201;
      ctx.response.body = SuccessResult(model, 'Entity created successfully');
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },

  async updateApp(ctx) {
    const dto = ctx.request.body?.data;

    if (!dto || !dto.id) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('DTO with valid id is required');
      return;
    }

    try {
      const existingEntity = await strapi.db
        .query('api::person.person')
        .findOne({ where: { id: dto.id }, populate: { user: true } }) as unknown as PersonEntity;

      if (!existingEntity) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`Entity not found by id = ${dto.id}`);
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

      const updatedEntity = await strapi.entityService.update('api::person.person', dto.id, {
        data: updatedData,
        populate: { user: true },
      }) as unknown as PersonEntity;

      const model = PersonConverter.toAppModel(updatedEntity);

      ctx.response.status = 200;
      ctx.response.body = SuccessResult(model, 'Entity updated successfully');
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },

  async deleteByIdApp(ctx) {
const rawId = ctx.request.body?.id;
const id = Number(rawId);

if (!rawId || !id || Number.isNaN(id)) {
  ctx.response.status = 400;
  ctx.response.body = FailureOutcome("Valid numeric id is required");
  return;
}

    try {
      const entity = await strapi.db
        .query('api::person.person')
        .findOne({ where: { id } });

      if (!entity) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`Entity with id '${id}' not found`);
        return;
      }
      const filterId = id as ID;

    await strapi.db
      .query('api::person.person')
      .delete({ where: { id: filterId } });

      ctx.response.status = 200;
      ctx.response.body = SuccessOutcome(`Entity with id '${id}' deleted successfully`);
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },

  async getByUserIdApp(ctx) {
    const rawId = ctx.request.body?.id;
    const id = Number(rawId);

    if (!rawId || !id || Number.isNaN(id)) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome("Valid numeric id is required");
      return;
    }

    try {
      const persons = await strapi.entityService.findMany('api::person.person', {
        filters: { user: { id } },
        populate: { user: true },
      }) as unknown as PersonEntity[];

      if (!persons || persons.length === 0) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`Person was not found by user id = ${id}`);
        return;
      }

      const dto = PersonConverter.toAppModel(persons[0]);

      ctx.response.status = 200;
      ctx.response.body = SuccessResult(dto);
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },

  async getByRoleApp(ctx) {
    const roleName = ctx.request.body?.data;

    if (!roleName) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('Role parameter is required');
      return;
    }

    try {
      // Знаходимо роль за назвою
      const roles = await strapi.entityService.findMany('plugin::users-permissions.role', {
        filters: { name: roleName },
      }) as unknown as any[];

      if (!roles || roles.length === 0) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`Role '${roleName}' not found`);
        return;
      }

      const roleId = roles[0].id;

      // Знаходимо користувачів з цією роллю
      const users = await strapi.entityService.findMany('plugin::users-permissions.user', {
        filters: { role: { id: roleId } },
        populate: { person: true },
      }) as unknown as any[];

      if (!users || users.length === 0) {
      ctx.response.status = 200;
      ctx.response.body = SuccessResult([]);
        return;
      }

      // Фільтруємо користувачів, які мають персону
      const userIds = users
        .filter(u => u.person)
        .map(u => u.id);

      // Знаходимо персони за userId
      const persons = await strapi.entityService.findMany('api::person.person', {
        filters: { user: { id: { $in: userIds } } },
        populate: { user: true },
      }) as unknown as PersonEntity[];

      const dtos = persons.map(PersonConverter.toAppModel);

      ctx.response.status = 200;
      ctx.response.body = SuccessResult(dtos);
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },
}));
