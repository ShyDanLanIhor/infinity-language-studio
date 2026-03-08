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
import { IRunOutcome } from '../../../outcome-result/run-outcome.interface';
import { DataRequest } from '../../../requests/basic/data.request';

// Minimal client-side shape of NamedEnumedIdInfo<TId, TEnum>.
// Keeping it consistent with your other *Info proxies: id + name.
export interface INamedEnumedIdInfo<TId, TEnum> {
    id: TId;
    name: string;
}

export class NamedEnumedIdInfo<TId, TEnum> implements INamedEnumedIdInfo<
    TId,
    TEnum
> {
    id: TId;
    name: string;

    constructor(data: NamedEnumedIdInfo<TId, TEnum>) {
        this.id = data.id;
        this.name = data.name;
    }
}

export abstract class NamedEnumedIdReadonlyServiceProxyBase<
    TDto extends DtoBase,
    TModel extends ModelBase,
    TId,
    TEnum,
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

    // GET /{entity}/retrieve-as-named-enumed-id-info-all
    public async retrieveAsNamedEnumedIdInfoAll(): Promise<
        RunResult<NamedEnumedIdInfo<TId, TEnum>[]>
    > {
        let result: RunResult<NamedEnumedIdInfo<TId, TEnum>[]>;
        try {
            const url = `${this.baseUrl}/retrieve-as-named-enumed-id-info-all`;
            const data = await firstValueFrom(
                this.httpClient.get<
                    IRunResult<INamedEnumedIdInfo<TId, TEnum>[]>
                >(url),
            );
            result = new RunResult(
                data.state,
                data.message,
                Array.isArray(data.value)
                    ? data.value.map((v) => new NamedEnumedIdInfo(v))
                    : [],
            );
        } catch (err: any) {
            console.error('Error fetching named-enumed-id-info all', err);
            if (
                'error' in err && err.error &&
                'state' in err.error &&
                'message' in err.error
            ) {
                result = new RunResult<NamedEnumedIdInfo<TId, TEnum>[]>(
                    err.error.state,
                    err.error.message,
                );
            } else {
                result = new RunResult<NamedEnumedIdInfo<TId, TEnum>[]>(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }
        return result!;
    }

    // POST /{entity}/retrieve-as-named-enumed-id-info-by-ids
    public async retrieveAsNamedEnumedIdInfoByIds(
        request: IdsRequest<TId>,
    ): Promise<RunResult<NamedEnumedIdInfo<TId, TEnum>[]>> {
        let result: RunResult<NamedEnumedIdInfo<TId, TEnum>[]>;
        try {
            const url = `${this.baseUrl}/retrieve-as-named-enumed-id-info-by-ids`;
            const data = await firstValueFrom(
                this.httpClient.post<
                    IRunResult<INamedEnumedIdInfo<TId, TEnum>[]>
                >(url, request),
            );
            result = new RunResult(
                data.state,
                data.message,
                Array.isArray(data.value)
                    ? data.value.map((v) => new NamedEnumedIdInfo(v))
                    : [],
            );
        } catch (err: any) {
            console.error('Error fetching named-enumed-id-info by ids', err);
            if (
                'error' in err && err.error &&
                'state' in err.error &&
                'message' in err.error
            ) {
                result = new RunResult<NamedEnumedIdInfo<TId, TEnum>[]>(
                    err.error.state,
                    err.error.message,
                );
            } else {
                result = new RunResult<NamedEnumedIdInfo<TId, TEnum>[]>(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }
        return result!;
    }

    // POST /{entity}/retrieve-as-named-enumed-id-info-by-id
    public async retrieveAsNamedEnumedIdInfoById(
        request: IdRequest<TId>,
    ): Promise<RunResult<NamedEnumedIdInfo<TId, TEnum>>> {
        let result: RunResult<NamedEnumedIdInfo<TId, TEnum>>;
        try {
            const url = `${this.baseUrl}/retrieve-as-named-enumed-id-info-by-id`;
            const data = await firstValueFrom(
                this.httpClient.post<
                    IRunResult<INamedEnumedIdInfo<TId, TEnum> | null>
                >(url, request),
            );
            result = new RunResult(data.state, data.message);
            if (data.value !== null && data.value !== undefined) {
                result.value = new NamedEnumedIdInfo(data.value);
            }
        } catch (err: any) {
            console.error('Error fetching named-enumed-id-info by id', err);
            if (
                'error' in err && err.error &&
                'state' in err.error &&
                'message' in err.error
            ) {
                result = new RunResult<NamedEnumedIdInfo<TId, TEnum>>(
                    err.error.state,
                    err.error.message,
                );
            } else {
                result = new RunResult<NamedEnumedIdInfo<TId, TEnum>>(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }
        return result!;
    }
}

export abstract class NamedEnumedIdAppendOnlyServiceProxyBase<
    TDto extends DtoBase,
    TModel extends ModelBase,
    TId,
    TEnum,
> extends NamedEnumedIdReadonlyServiceProxyBase<TDto, TModel, TId, TEnum> {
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

export abstract class NamedEnumedIdCrudServiceProxyBase<
    TDto extends DtoBase,
    TModel extends ModelBase,
    TId,
    TEnum,
> extends NamedEnumedIdAppendOnlyServiceProxyBase<TDto, TModel, TId, TEnum> {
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
