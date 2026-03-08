import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { LessonModel } from '../../../../types/models/lesson.model';
import { LessonDto } from '../../../../types/dtos/lesson.dto';
import { IdRequest } from '../../../../types/requests/basic/id.request';
import { RunResult } from '../../../../types/outcome-result/run-result.result';
import { firstValueFrom } from 'rxjs';
import { IRunResult } from '../../../../types/outcome-result/run-result.interface';
import { OutresStatus } from '../../../../types/outcome-result/outres-status.enum';
import { NamableIdCrudServiceProxyBase } from '../../../../types/basic/services/proxy/namable-id-model-service-proxy-base.basic';

@Injectable({
    providedIn: 'root',
})
export class LessonService extends NamableIdCrudServiceProxyBase<
    LessonDto,
    LessonModel,
    string
> {
    protected override intializeEntityName(): string {
        return `lesson`;
    }

    protected override mapToModel(iModel: LessonDto): LessonModel {
        return LessonModel.fromDto(iModel);
    }

    constructor(httpClient: HttpClient) {
        super(httpClient);
    }

    public async getByUserId(
        request: IdRequest,
    ): Promise<RunResult<LessonModel[]>> {
        let result: RunResult<LessonModel[]>;

        try {
            const url = `${this.baseUrl}/get-by-user-id`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunResult<LessonDto[]>>(url, request),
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
                    result = new RunResult<LessonModel[]>(
                        error.status,
                        error.message,
                    );
                }
            } else {
                result = new RunResult<LessonModel[]>(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }

        return result!;
    }
}
