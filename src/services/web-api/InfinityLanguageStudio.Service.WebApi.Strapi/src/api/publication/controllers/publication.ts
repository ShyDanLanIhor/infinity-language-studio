/**
 * publication controller
 */

type ID = number;
type DocumentID = string;
type DateTimeValue = string;

export interface PublicationEntity {
  id: ID;
  documentId: DocumentID;
  locale?: string;
  createdAt?: DateTimeValue;
  publishedAt?: DateTimeValue;
  updatedAt?: DateTimeValue;
  description?: string;
  name?: string;
  publishedDateTime?: DateTimeValue;
}

export interface PublicationModel {
  id: string;
  name: string;
  description: string;
  publishedDateTime: Date;
}

export class PublicationConverter {
  static toModel(entity: PublicationEntity): PublicationModel {
    return {
      id: String(entity.id),
      name: entity.name ?? '',
      description: entity.description ?? '',
      publishedDateTime: entity.publishedDateTime ? new Date(entity.publishedDateTime) : new Date(0),
    };
  }

static toEntity(model: PublicationModel): PublicationEntity {
  const publishedDate =
    model.publishedDateTime instanceof Date
      ? model.publishedDateTime
      : new Date(model.publishedDateTime);

  return {
    id: Number(model.id) || undefined,
    name: model.name,
    description: model.description,
    publishedDateTime: publishedDate.toISOString(),
    documentId: '',
  };
}

}

export function validatePublication(entity: any): string[] {
  const errors: string[] = [];
  if (!entity.name) errors.push('name is required');
  if (!entity.description) errors.push('description is required');
  return errors;
}


import { factories } from '@strapi/strapi';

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

export default factories.createCoreController('api::publication.publication', ({ strapi }) => ({

  async retrieveAll(ctx) {
    const entities = await strapi.entityService.findMany('api::publication.publication', {
      sort: { publishedDateTime: 'desc' },
    });
    const dtos = entities.map(PublicationConverter.toModel);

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
      const entities = await strapi.entityService.findMany('api::publication.publication', {
        filters: { id: { $in: ids } },
        sort: { publishedDateTime: 'desc' },
      });

      const dtos = entities.map(PublicationConverter.toModel);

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
  ctx.response.body = FailureOutcome("Valid numeric id is required " + rawId + " " + id);
  return;
}

const filterId = id as ID;

    try {
      const entity = await strapi.db.query('api::publication.publication').findOne({ where: { id: filterId } }) as undefined as PublicationEntity;

      if (!entity) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`Entity with id ${rawId} not found`);
        return;
      }

      const dto = PublicationConverter.toModel(entity);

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

    const entityData = PublicationConverter.toEntity(dto);

    const validationErrors = validatePublication(entityData);
    if (validationErrors.length) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome(`Validation failed: ${validationErrors.join(', ')}`);
      return;
    }

    try {
      const created = await strapi.entityService.create('api::publication.publication', {
        data: entityData,
      }) as undefined as PublicationEntity;

      const model = PublicationConverter.toModel(created)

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
        .query('api::publication.publication')
        .findOne({ where: { id: dto.id } });

      if (!existing) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`Entity not found by id = ${dto.id}`);
        return;
      }

      const updatedData = { ...dto };
      delete updatedData.id;

      const validationErrors = validatePublication(updatedData);
      if (validationErrors.length) {
        ctx.response.status = 400;
        ctx.response.body = FailureOutcome(`Validation failed: ${validationErrors.join(', ')}`);
        return;
      }

      const updatedEntity = await strapi.entityService.update('api::publication.publication', dto.id, {
        data: updatedData,
      }) as undefined as PublicationEntity;

      const model = PublicationConverter.toModel(updatedEntity);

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
        .query('api::publication.publication')
        .findOne({ where: { id } });

      if (!entity) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`Entity with id '${id}' not found`);
        return;
      }

const filterId = id as ID;

    await strapi.db
      .query('api::publication.publication')
      .delete({ where: { id: filterId } });

      ctx.response.status = 200;
      ctx.response.body = SuccessOutcome(`Entity with id '${id}' deleted successfully`);
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message);
    }
  },

  async getAllPublished(ctx) {
    try {
      const nowIso = new Date().toISOString();
      const entities = await strapi.entityService.findMany('api::publication.publication', {
        filters: { publishedDateTime: { $lte: nowIso } },
        sort: { publishedDateTime: 'desc' },
      });

      const dtos = entities.map(PublicationConverter.toModel);

      ctx.response.status = 200;
      ctx.response.body = SuccessResult(dtos);
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },
}));
