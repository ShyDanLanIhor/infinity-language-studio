import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { ModelServiceProxyBase } from './model-service-proxy-base.basic';
import { DtoBase } from '../../../dtos/basic/base.dto';
import { ModelBase } from '../../../models/basic/base.model';
import { RunResult } from '../../../outcome-result/run-result.result';
import { IRunResult } from '../../../outcome-result/run-result.interface';
import { OutresStatus } from '../../../outcome-result/outres-status.enum';
import { IdsRequest } from '../../../requests/basic/ids.request';
import { IdRequest } from '../../../requests/basic/id.request';
import { RunOutcome } from '../../../outcome-result/run-outcome.result';
import { DataRequest } from '../../../requests/basic/data.request';
import { IRunOutcome } from '../../../outcome-result/run-outcome.interface';

// Minimal client-side shape of IdInfo<TId>
export interface IIdInfo<TId> {
    id: TId;
}

export class IdInfo<TId> implements IIdInfo<TId> {
    id: TId;

    constructor(data: IIdInfo<TId>) {
        this.id = data.id;
    }
}

export abstract class IdReadonlyServiceProxyBase<
    TDto extends DtoBase,
    TModel extends ModelBase,
    TId,
> extends ModelServiceProxyBase<TDto, TModel> {
    protected constructor(protected override httpClient: HttpClient) {
        super(httpClient);
    }

    // GET /{entity}/retrieve-all
    public async retrieveAll(): Promise<RunResult<TModel[]>> {
        let result: RunResult<TModel[]>;
        try {
            const url = `${this.baseUrl}/retrieve-all`;
            const data = await firstValueFrom(
                this.httpClient.get<IRunResult<TDto[]>>(url),
            );
            result = new RunResult(
                data.state,
                data.message,
                Array.isArray(data.value)
                    ? data.value.map((i) => this.mapToModel(i))
                    : [],
            );
        } catch (err: any) {
            console.error('Error fetching data', err);
            if (
                'error' in err && err.error &&
                'state' in err.error &&
                'message' in err.error
            ) {
                result = new RunResult<TModel[]>(
                    err.error.state,
                    err.error.message,
                );
            } else {
                result = new RunResult<TModel[]>(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }
        return result!;
    }

    // GET /{entity}/retrieve-as-ids-all
    public async retrieveAsIdsAll(): Promise<RunResult<TId[]>> {
        let result: RunResult<TId[]>;
        try {
            const url = `${this.baseUrl}/retrieve-as-ids-all`;
            const data = await firstValueFrom(
                this.httpClient.get<IRunResult<TId[]>>(url),
            );
            result = new RunResult(
                data.state,
                data.message,
                Array.isArray(data.value) ? data.value : [],
            );
        } catch (err: any) {
            console.error('Error fetching ids', err);
            if (
                'error' in err && err.error &&
                'state' in err.error &&
                'message' in err.error
            ) {
                result = new RunResult<TId[]>(
                    err.error.state,
                    err.error.message,
                );
            } else {
                result = new RunResult<TId[]>(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }
        return result!;
    }

    // POST /{entity}/retrieve-by-ids
    public async retrieveByIds(
        request: IdsRequest<TId>,
    ): Promise<RunResult<TModel[]>> {
        let result: RunResult<TModel[]>;
        try {
            const url = `${this.baseUrl}/retrieve-by-ids`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunResult<TDto[]>>(url, request),
            );
            result = new RunResult(
                data.state,
                data.message,
                Array.isArray(data.value)
                    ? data.value.map((i) => this.mapToModel(i))
                    : [],
            );
        } catch (err: any) {
            console.error('Error fetching by ids', err);
            if (
                'error' in err && err.error &&
                'state' in err.error &&
                'message' in err.error
            ) {
                result = new RunResult<TModel[]>(
                    err.error.state,
                    err.error.message,
                );
            } else {
                result = new RunResult<TModel[]>(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }
        return result!;
    }

    // POST /{entity}/retrieve-by-id
    public async retrieveById(
        request: IdRequest<TId>,
    ): Promise<RunResult<TModel>> {
        let result: RunResult<TModel>;
        try {
            const url = `${this.baseUrl}/retrieve-by-id`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunResult<TDto | null>>(url, request),
            );
            result = new RunResult(data.state, data.message);
            if (data.value !== null && data.value !== undefined) {
                result.value = this.mapToModel(data.value);
            }
        } catch (err: any) {
            console.error('Error fetching by id', err);
            if (
                'error' in err && err.error &&
                'state' in err.error &&
                'message' in err.error
            ) {
                result = new RunResult<TModel>(
                    err.error.state,
                    err.error.message,
                );
            } else {
                result = new RunResult<TModel>(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }
        return result!;
    }

    // GET /{entity}/retrieve-as-id-info-all
    public async retrieveAsIdInfoAll(): Promise<RunResult<IdInfo<TId>[]>> {
        let result: RunResult<IdInfo<TId>[]>;
        try {
            const url = `${this.baseUrl}/retrieve-as-id-info-all`;
            const data = await firstValueFrom(
                this.httpClient.get<IRunResult<IIdInfo<TId>[]>>(url),
            );
            result = new RunResult(
                data.state,
                data.message,
                Array.isArray(data.value)
                    ? data.value.map((v) => new IdInfo(v))
                    : [],
            );
        } catch (err: any) {
            console.error('Error fetching id-info all', err);
            if (
                'error' in err && err.error &&
                'state' in err.error &&
                'message' in err.error
            ) {
                result = new RunResult<IdInfo<TId>[]>(
                    err.error.state,
                    err.error.message,
                );
            } else {
                result = new RunResult<IdInfo<TId>[]>(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }
        return result!;
    }

    // POST /{entity}/retrieve-as-id-info-by-ids
    public async retrieveAsIdInfoByIds(
        request: IdsRequest<TId>,
    ): Promise<RunResult<IdInfo<TId>[]>> {
        let result: RunResult<IdInfo<TId>[]>;
        try {
            const url = `${this.baseUrl}/retrieve-as-id-info-by-ids`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunResult<IIdInfo<TId>[]>>(url, request),
            );
            result = new RunResult(
                data.state,
                data.message,
                Array.isArray(data.value)
                    ? data.value.map((v) => new IdInfo(v))
                    : [],
            );
        } catch (err: any) {
            console.error('Error fetching id-info by ids', err);
            if (
                'error' in err && err.error &&
                'state' in err.error &&
                'message' in err.error
            ) {
                result = new RunResult<IdInfo<TId>[]>(
                    err.error.state,
                    err.error.message,
                );
            } else {
                result = new RunResult<IdInfo<TId>[]>(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }
        return result!;
    }

    // POST /{entity}/retrieve-as-id-info-by-id
    public async retrieveAsIdInfoById(
        request: IdRequest<TId>,
    ): Promise<RunResult<IdInfo<TId>>> {
        let result: RunResult<IdInfo<TId>>;
        try {
            const url = `${this.baseUrl}/retrieve-as-id-info-by-id`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunResult<IIdInfo<TId> | null>>(
                    url,
                    request,
                ),
            );
            result = new RunResult(data.state, data.message);
            if (data.value !== null && data.value !== undefined) {
                result.value = new IdInfo(data.value);
            }
        } catch (err: any) {
            console.error('Error fetching id-info by id', err);
            if (
                'error' in err && err.error &&
                'state' in err.error &&
                'message' in err.error
            ) {
                result = new RunResult<IdInfo<TId>>(
                    err.error.state,
                    err.error.message,
                );
            } else {
                result = new RunResult<IdInfo<TId>>(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }
        return result!;
    }
}

export abstract class IdAppendOnlyServiceProxyBase<
    TDto extends DtoBase,
    TModel extends ModelBase,
    TId,
> extends IdReadonlyServiceProxyBase<TDto, TModel, TId> {
    protected constructor(protected override httpClient: HttpClient) {
        super(httpClient);
    }

    // POST /{entity}/create
    public async create(request: DataRequest<TDto>): Promise<RunOutcome> {
        let result: RunOutcome;
        try {
            const url = `${this.baseUrl}/create`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunOutcome>(url, request),
            );
            result = new RunOutcome(data.state, data.message);
        } catch (err: any) {
            console.error('Error creating entity', err);
            if (
                'error' in err && err.error &&
                'state' in err.error &&
                'message' in err.error
            ) {
                result = new RunOutcome(err.error.state, err.error.message);
            } else {
                result = new RunOutcome(
                    OutresStatus.Failure,
                    'Error creating entity',
                );
            }
        }
        return result!;
    }
}

export abstract class IdCrudServiceProxyBase<
    TDto extends DtoBase,
    TModel extends ModelBase,
    TId,
> extends IdAppendOnlyServiceProxyBase<TDto, TModel, TId> {
    protected constructor(protected override httpClient: HttpClient) {
        super(httpClient);
    }

    // PUT /{entity}/update
    public async update(request: DataRequest<TDto>): Promise<RunOutcome> {
        let result: RunOutcome;
        try {
            const url = `${this.baseUrl}/update`;
            const data = await firstValueFrom(
                this.httpClient.put<IRunOutcome>(url, request),
            );
            result = new RunOutcome(data.state, data.message);
        } catch (err: any) {
            console.error('Error updating entity', err);
            if (
                'error' in err && err.error &&
                'state' in err.error &&
                'message' in err.error
            ) {
                result = new RunOutcome(err.error.state, err.error.message);
            } else {
                result = new RunOutcome(
                    OutresStatus.Failure,
                    'Error updating entity',
                );
            }
        }
        return result!;
    }

    // PUT /{entity}/create-or-update
    public async createOrUpdate(
        request: DataRequest<TDto>,
    ): Promise<RunOutcome> {
        let result: RunOutcome;
        try {
            const url = `${this.baseUrl}/create-or-update`;
            const data = await firstValueFrom(
                this.httpClient.put<IRunOutcome>(url, request),
            );
            result = new RunOutcome(data.state, data.message);
        } catch (err: any) {
            console.error('Error creating or updating entity', err);
            if (
                'error' in err && err.error &&
                'state' in err.error &&
                'message' in err.error
            ) {
                result = new RunOutcome(err.error.state, err.error.message);
            } else {
                result = new RunOutcome(
                    OutresStatus.Failure,
                    'Error creating or updating entity',
                );
            }
        }
        return result!;
    }

    // POST /{entity}/delete
    public async delete(request: DataRequest<TDto>): Promise<RunOutcome> {
        let result: RunOutcome;
        try {
            const url = `${this.baseUrl}/delete`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunOutcome>(url, request),
            );
            result = new RunOutcome(data.state, data.message);
        } catch (err: any) {
            console.error('Error deleting entity', err);
            if (
                'error' in err && err.error &&
                'state' in err.error &&
                'message' in err.error
            ) {
                result = new RunOutcome(err.error.state, err.error.message);
            } else {
                result = new RunOutcome(
                    OutresStatus.Failure,
                    'Error deleting entity',
                );
            }
        }
        return result!;
    }

    // POST /{entity}/delete-by-id
    public async deleteById(request: IdRequest<TId>): Promise<RunOutcome> {
        let result: RunOutcome;
        try {
            const url = `${this.baseUrl}/delete-by-id`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunOutcome>(url, request),
            );
            result = new RunOutcome(data.state, data.message);
        } catch (err: any) {
            console.error('Error deleting entity by id', err);
            if (
                'error' in err && err.error &&
                'state' in err.error &&
                'message' in err.error
            ) {
                result = new RunOutcome(err.error.state, err.error.message);
            } else {
                result = new RunOutcome(
                    OutresStatus.Failure,
                    'Error deleting entity by id',
                );
            }
        }
        return result!;
    }
}
