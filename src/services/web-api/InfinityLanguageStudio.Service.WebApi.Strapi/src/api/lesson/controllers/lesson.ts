/**
 * lesson controller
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

export interface INamedIdInfo<TId> {
  id: TId;
  name: string;
}

export interface LessonEntity {
    id: ID;
    documentId: DocumentID;
    locale?: string;
    createdAt?: DateTimeValue;
    description?: string;
    name?: string;
    publishedAt?: DateTimeValue;
    updatedAt?: DateTimeValue;
    plannedEndDateTime?: DateTimeValue;
    plannedStartDateTime?: DateTimeValue;
    template?: INamedIdInfo<ID>;
    templateId?: ID;
    owner: IPersonNamingIdInfo<ID>;
    ownerId: ID;
    teachers: IPersonNamingIdInfo<ID>[];
    students: IPersonNamingIdInfo<ID>[];
}


export interface LessonModel {
    id: string;
    name?: string;
    description?: string;
    plannedStartDateTime: Date;
    plannedEndDateTime: Date;
    template?: INamedIdInfo<string>;
    templateId?: string;
    owner: IPersonNamingIdInfo<string>;
    ownerId: string;
    teachers: IPersonNamingIdInfo<string>[];
    students: IPersonNamingIdInfo<string>[];
}

export class LessonConverter {
  static toModel(entity: LessonEntity): LessonModel {
    return {
      id: String(entity.id),
      name: entity.name,
      description: entity.description,
      plannedStartDateTime: entity.plannedStartDateTime ? new Date(entity.plannedStartDateTime) : new Date(),
      plannedEndDateTime: entity.plannedEndDateTime ? new Date(entity.plannedEndDateTime) : new Date(),
      templateId: entity.templateId ? String(entity.templateId) : undefined,
      template: entity.template ? { id: String(entity.template.id), name: entity.template.name } : undefined,
      ownerId: String(entity.ownerId),
      owner: { ...entity.owner, id: String(entity.owner.id) },
      teachers: entity.teachers?.map(t => ({ ...t, id: String(t.id) })) ?? [],
      students: entity.students?.map(s => ({ ...s, id: String(s.id) })) ?? [],
    };
  }

  static toEntity(model: LessonModel): any {
    const toIso = (v: any) => {
      if (!v) return v;
      const d = v instanceof Date ? v : new Date(v);
      return d.toISOString();
    };
    const toId = (value: any) => {
      if (value === null || value === undefined || value === '') return undefined;
      const n = Number(value);
      if (!Number.isInteger(n) || n <= 0) return undefined;
      return n;
    };

    return {
      name: model.name,
      description: model.description,
      plannedStartDateTime: toIso(model.plannedStartDateTime),
      plannedEndDateTime: toIso(model.plannedEndDateTime),
      template: toId(model.templateId),
      owner: toId(model.ownerId),
      teachers: model.teachers?.map(t => toId(t.id)).filter(v => v !== undefined) ?? [],
      students: model.students?.map(s => toId(s.id)).filter(v => v !== undefined) ?? [],
      documentId: '', // дефолт
    };
  }
}

export function validateLessonEntity(entity: any): string[] {
  const errors: string[] = [];
  if (!entity.name) errors.push('name is required');
  if (!entity.owner) errors.push('owner is required ' + JSON.stringify(entity.owner));
  if (!entity.plannedStartDateTime) errors.push('plannedStartDateTime is required');
  if (!entity.plannedEndDateTime) errors.push('plannedEndDateTime is required');
  return errors;
}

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

import { factories } from '@strapi/strapi';

export default factories.createCoreController('api::lesson.lesson', ({ strapi }) => ({
  async retrieveAll(ctx) {
    const lessons = await strapi.entityService.findMany('api::lesson.lesson', {
      populate: ['owner', 'teachers', 'students', 'template'],
    }) as unknown as LessonEntity[];

    const dtos = lessons.map(LessonConverter.toModel);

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
      const lessons = await strapi.entityService.findMany('api::lesson.lesson', {
        filters: { id: { $in: ids } },
        populate: ['owner', 'teachers', 'students', 'template'],
      }) as unknown as LessonEntity[];

      const dtos = lessons.map(LessonConverter.toModel);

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
      const lesson = await strapi.db
        .query('api::lesson.lesson')
        .findOne({ where: { id: filterId }, populate: ['owner', 'teachers', 'students', 'template'] }) as unknown as LessonEntity | null;

      if (!lesson) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`Lesson not found by id = ${rawId}`);
        return;
      }

      const dto = LessonConverter.toModel(lesson);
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

    const entityData = LessonConverter.toEntity(dto);
    // Перевірка існування template, якщо передано
    if (entityData.template) {
      const templateExists = await strapi.entityService.findOne('api::lesson-template.lesson-template', entityData.template);
      if (!templateExists) {
        ctx.response.status = 400;
        ctx.response.body = FailureOutcome('Template does not exist');
        return;
      }
    }
    const validationErrors = validateLessonEntity(entityData);
    if (validationErrors.length > 0) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome(`Validation failed: ${validationErrors.join(', ')}`);
      return;
    }

    try {
      const created = await strapi.entityService.create('api::lesson.lesson', {
        data: entityData,
        populate: ['owner', 'teachers', 'students', 'template'],
      }) as unknown as LessonEntity;

      ctx.response.status = 201;
      ctx.response.body = SuccessResult(LessonConverter.toModel(created), 'Lesson created successfully');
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
      const existing = await strapi.db
        .query('api::lesson.lesson')
        .findOne({ where: { id: dto.id }, populate: ['owner', 'teachers', 'students', 'template'] }) as unknown as LessonEntity;

      if (!existing) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`Lesson not found by id = ${dto.id}`);
        return;
      }

      const updatedData = { ...LessonConverter.toEntity(dto) };
      delete (updatedData as any).id;

      if (updatedData.template) {
        const templateExists = await strapi.entityService.findOne('api::lesson-template.lesson-template', updatedData.template);
        if (!templateExists) {
          ctx.response.status = 400;
          ctx.response.body = FailureOutcome('Template does not exist');
          return;
        }
      }

      const validationErrors = validateLessonEntity(updatedData);
      if (validationErrors.length > 0) {
        ctx.response.status = 400;
        ctx.response.body = FailureOutcome(`Validation failed: ${validationErrors.join(', ')}`);
        return;
      }

      const updated = await strapi.entityService.update('api::lesson.lesson', dto.id, {
        data: updatedData,
        populate: ['owner', 'teachers', 'students', 'template'],
      }) as unknown as LessonEntity;

      ctx.response.status = 200;
      ctx.response.body = SuccessResult(LessonConverter.toModel(updated), 'Lesson updated successfully');
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message + JSON.stringify(dto) || 'Internal server error');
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
        .query('api::lesson.lesson')
        .findOne({ where: { id } });
      if (!entity) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`Lesson with id '${id}' not found`);
        return;
      }
      const filterId = id as ID;

    await strapi.db
      .query('api::lesson.lesson')
      .delete({ where: { id: filterId } });

      ctx.response.status = 200;
      ctx.response.body = SuccessOutcome(`Lesson with id '${id}' deleted successfully`);
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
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
        const lessons = await strapi.entityService.findMany('api::lesson.lesson', {
          populate: ['owner', 'teachers', 'students', 'template'],
        }) as unknown as LessonEntity[];

        const dtos = lessons.map(LessonConverter.toModel);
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
        orFilters.push({ teachers: { id: personId } });
        orFilters.push({ owner: { id: personId } });
      }
      if (isStudent) {
        orFilters.push({ students: { id: personId } });
        orFilters.push({ owner: { id: personId } });
      }

      if (orFilters.length === 0) {
        ctx.response.status = 200;
        ctx.response.body = SuccessResult([]);
        return;
      }

      const lessons = await strapi.entityService.findMany('api::lesson.lesson', {
        filters: { $or: orFilters },
        populate: ['owner', 'teachers', 'students', 'template'],
      }) as unknown as LessonEntity[];

      const dtos = lessons.map(LessonConverter.toModel);
      ctx.response.status = 200;
      ctx.response.body = SuccessResult(dtos);
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },
}));

