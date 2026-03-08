/**
 * lesson-template controller
 */

type ID = number;
type DocumentID = string;
type DateTimeValue = string;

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

export interface LessonTemplateEntity {
  id: ID;
  documentId: DocumentID;
  locale?: string;
  createdAt?: DateTimeValue;
  description?: string;
  name?: string;
  publishedAt?: DateTimeValue;
  updatedAt?: DateTimeValue;
  owner: IPersonNamingIdInfo<ID>;
  ownerId: ID;
  defaultTeachers: IPersonNamingIdInfo<ID>[];
  defaultStudents: IPersonNamingIdInfo<ID>[];
}

export interface LessonTemplateModel {
  id: string;
  name?: string;
  description?: string;
  owner: IPersonNamingIdInfo<string>;
  ownerId: string;
  defaultTeachers: IPersonNamingIdInfo<string>[];
  defaultStudents: IPersonNamingIdInfo<string>[];
}

export class LessonTemplateConverter {
  static personToStringId(person: IPersonNamingIdInfo<ID>): IPersonNamingIdInfo<string> {
    return {
      ...person,
      id: String(person.id),
    };
  }

  static personToNumberId(person: IPersonNamingIdInfo<string>): IPersonNamingIdInfo<ID> {
    return {
      ...person,
      id: Number(person.id),
    };
  }

  static toModel(entity: LessonTemplateEntity): LessonTemplateModel {
    return {
      id: String(entity.id),
      name: entity.name,
      description: entity.description,
      owner: LessonTemplateConverter.personToStringId(entity.owner),
      ownerId: String(entity.ownerId),
      defaultTeachers: entity.defaultTeachers.map(LessonTemplateConverter.personToStringId),
      defaultStudents: entity.defaultStudents.map(LessonTemplateConverter.personToStringId),
    };
  }

  static toEntity(model: LessonTemplateModel): any {
    const toId = (value: any) => {
      if (value === null || value === undefined || value === '') return undefined;
      const n = Number(value);
      if (!Number.isInteger(n) || n <= 0) return undefined;
      return n;
    };

    return {
      id: Number(model.id) || undefined,
      documentId: '',
      name: model.name,
      description: model.description,
      owner: toId(model.ownerId),
      ownerId: Number(model.ownerId),
      defaultTeachers: model.defaultTeachers?.map(t => toId(t.id)).filter(v => v !== undefined) ?? [],
      defaultStudents: model.defaultStudents?.map(s => toId(s.id)).filter(v => v !== undefined) ?? [],
    };
  }
}

export function validateLessonTemplate(entity: any): string[] {
  const errors: string[] = [];
  if (!entity.description) errors.push('description is required');
  if (!entity.owner) errors.push('owner is required');
  return errors;
}


import { factories } from '@strapi/strapi'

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

export default factories.createCoreController('api::lesson-template.lesson-template', ({ strapi }) => ({

  async retrieveAll(ctx) {
    const entities = await strapi.entityService.findMany('api::lesson-template.lesson-template', {
      populate: ['owner', 'defaultTeachers', 'defaultStudents'],
    });

    const dtos = entities.map(LessonTemplateConverter.toModel);

    ctx.response.status = 200;
    ctx.response.body = SuccessResult(dtos);
  },

  async retrieveByIds(ctx) {
    const ids = ctx.request.body?.ids;

    if (!Array.isArray(ids)) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome("Ids are required and must be an array");
      return;
    }

    try {
      const entities = await strapi.entityService.findMany('api::lesson-template.lesson-template', {
        filters: { id: { $in: ids } },
        populate: ['owner', 'defaultTeachers', 'defaultStudents'],
      });

      const dtos = entities.map(LessonTemplateConverter.toModel);

      ctx.response.status = 200;
      ctx.response.body = SuccessResult(dtos);
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message);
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
      const entity = await strapi.db
      .query('api::lesson-template.lesson-template')
      .findOne({ where: { id: filterId },
        populate: ['owner', 'defaultTeachers', 'defaultStudents'],
      }) as undefined as LessonTemplateEntity;

      if (!entity) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`Entity with id ${rawId} not found`);
        return;
      }

      const dto = LessonTemplateConverter.toModel(entity);

      ctx.response.status = 200;
      ctx.response.body = SuccessResult(dto);
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message);
    }
  },

  async create(ctx) {
    const dto = ctx.request.body?.data;

    if (!dto) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome("DTO data is required");
      return;
    }

    const entityData = LessonTemplateConverter.toEntity(dto);

    const validationErrors = validateLessonTemplate(entityData);
    if (validationErrors.length) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome(`Validation failed: ${validationErrors.join(', ')}`);
      return;
    }

    try {
      const created = await strapi.entityService.create('api::lesson-template.lesson-template', {
        data: entityData,
        populate: ['owner', 'defaultTeachers', 'defaultStudents'],
      }) as undefined as LessonTemplateEntity;

      const model = LessonTemplateConverter.toModel(created);

      ctx.response.status = 201;
      ctx.response.body = SuccessResult(model, "Entity created successfully");
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message);
    }
  },

  async update(ctx) {
    const dto = ctx.request.body?.data;

    if (!dto || !dto.id) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome("DTO with valid id is required");
      return;
    }

    try {
      const existing = await strapi.db
        .query('api::lesson-template.lesson-template')
        .findOne({ where: { id: dto.id } });

      if (!existing) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`Entity not found by id = ${dto.id}`);
        return;
      }

      const updatedData = { ...dto };
      delete updatedData.id;

      const validationErrors = validateLessonTemplate(updatedData);
      if (validationErrors.length) {
        ctx.response.status = 400;
        ctx.response.body = FailureOutcome(`Validation failed: ${validationErrors.join(', ')}`);
        return;
      }

      const updatedEntity = await strapi.entityService.update('api::lesson-template.lesson-template', dto.id, {
        data: updatedData,
        populate: ['owner', 'defaultTeachers', 'defaultStudents'],
      }) as undefined as LessonTemplateEntity;

      const model = LessonTemplateConverter.toModel(updatedEntity);

      ctx.response.status = 200;
      ctx.response.body = SuccessResult(model, "Entity updated successfully");
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message);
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
        .query('api::lesson-template.lesson-template')
        .findOne({ where: { id } });

      if (!entity) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`Entity with id '${id}' not found`);
        return;
      }
      const filterId = id as ID;

    await strapi.db
      .query('api::lesson-template.lesson-template')
      .delete({ where: { id: filterId } });

      ctx.response.status = 200;
      ctx.response.body = SuccessOutcome(`Entity with id '${id}' deleted successfully`);
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message);
    }
  },
  
  async getByUserId(ctx) {
    const rawId = ctx.request.body?.id;
    const userId = Number(rawId);

    if (!rawId || !userId || Number.isNaN(userId)) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome("Valid numeric id is required");
      return;
    }
    
    try {
      const user = await strapi.db
        .query('plugin::users-permissions.user')
        .findOne({ where: { id: userId }, populate: { role: true, person: true } }) as unknown as any;

      if (!user) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome('Could not find user by id.');
        return;
      }

      const roleName: string | undefined = user.role?.name;
      const isAdmin = roleName === 'Administrator';
      const isTeacher = roleName === 'Teacher';
      const isStudent = roleName === 'Student';

      if (isAdmin) {
        const entities = await strapi.entityService.findMany('api::lesson-template.lesson-template', {
          populate: ['owner', 'defaultTeachers', 'defaultStudents'],
        }) as unknown as LessonTemplateEntity[];

        const dtos = entities.map(LessonTemplateConverter.toModel);
        ctx.response.status = 200;
        ctx.response.body = SuccessResult(dtos);
        return;
      }

      const person = user.person;
      if (!person) {
        ctx.response.status = 400;
        ctx.response.body = FailureOutcome('User does not have associated person entity.');
        return;
      }

      const personId = Number(person.id) as ID;

      const orFilters: any[] = [];
      if (isTeacher) {
        orFilters.push({ defaultTeachers: { id: personId } });
        orFilters.push({ owner: { id: personId } });
      }
      if (isStudent) {
        orFilters.push({ defaultStudents: { id: personId } });
        orFilters.push({ owner: { id: personId } });
      }

      if (orFilters.length === 0) {
        ctx.response.status = 200;
        ctx.response.body = SuccessResult([]);
        return;
      }

      const entities = await strapi.entityService.findMany('api::lesson-template.lesson-template', {
        filters: { $or: orFilters },
        populate: ['owner', 'defaultTeachers', 'defaultStudents'],
      }) as unknown as LessonTemplateEntity[];

      const dtos = entities.map(LessonTemplateConverter.toModel);
      ctx.response.status = 200;
      ctx.response.body = SuccessResult(dtos);
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },
}));
