import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { AppPersonModel } from '../../../../types/models/app-person.model';
import { AppPersonDto } from '../../../../types/dtos/app-person.dto';
import { IdRequest } from '../../../../types/requests/basic/id.request';
import { RunResult } from '../../../../types/outcome-result/run-result.result';
import { API_SERVICE_ENDPOINT_PREFIX } from '../../service.constant';
import { firstValueFrom } from 'rxjs';
import { IRunResult } from '../../../../types/outcome-result/run-result.interface';
import { OutresStatus } from '../../../../types/outcome-result/outres-status.enum';
import { DataRequest } from '../../../../types/requests/basic/data.request';
import { PersonNamingIdCrudServiceProxyBase } from '../../../../types/basic/services/proxy/person-naming-id-model-service-proxy-base.basic';

@Injectable({
    providedIn: 'root',
})
export class AppPersonService extends PersonNamingIdCrudServiceProxyBase<
    AppPersonDto,
    AppPersonModel,
    string
> {
    protected override intializeEntityName(): string {
        return `app-person`;
    }

    protected override mapToModel(iModel: AppPersonDto): AppPersonModel {
        return AppPersonModel.fromDto(iModel);
    }

    constructor(httpClient: HttpClient) {
        super(httpClient);
    }

    public async getByUserId(
        request: IdRequest,
    ): Promise<RunResult<AppPersonModel>> {
        let result: RunResult<AppPersonModel>;

        try {
            const url = `${API_SERVICE_ENDPOINT_PREFIX}/${this.entityName}/get-by-user-id`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunResult<AppPersonDto>>(url, request),
            );
            result = new RunResult(data.state, data.message);
            if (data.value !== null) {
                result.value = this.mapToModel(data.value);
            }
        } catch (err: any) {
            console.error('Error fetching data', err);

            if ('error' in err) {
                const error = err.error;

                if ('status' in error && 'message' in error) {
                    result = new RunResult<AppPersonModel>(
                        error.status,
                        error.message,
                    );
                }
            } else {
                result = new RunResult<AppPersonModel>(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }

        return result!;
    }

    public async getByRole(
        request: DataRequest<string>,
    ): Promise<RunResult<AppPersonModel[]>> {
        let result: RunResult<AppPersonModel[]>;

        try {
            const url = `${API_SERVICE_ENDPOINT_PREFIX}/${this.entityName}/get-by-role`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunResult<AppPersonDto[]>>(url, request),
            );
            result = new RunResult(
                data.state,
                data.message,
                Array.isArray(data.value)
                    ? data.value.map((iModel) => this.mapToModel(iModel))
                    : [],
            );
        } catch (err: any) {
            console.error('Error fetching data', err);

            if ('error' in err) {
                const error = err.error;

                if ('status' in error && 'message' in error) {
                    result = new RunResult<AppPersonModel[]>(
                        error.status,
                        error.message,
                    );
                }
            } else {
                result = new RunResult<AppPersonModel[]>(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }

        return result!;
    }
}
