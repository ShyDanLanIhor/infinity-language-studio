import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { LessonTemplateModel } from '../../../../types/models/lesson-template.model';
import { LessonTemplateDto } from '../../../../types/dtos/lesson-template.dto';
import { IdRequest } from '../../../../types/requests/basic/id.request';
import { RunResult } from '../../../../types/outcome-result/run-result.result';
import { firstValueFrom } from 'rxjs';
import { IRunResult } from '../../../../types/outcome-result/run-result.interface';
import { OutresStatus } from '../../../../types/outcome-result/outres-status.enum';
import { NamedIdCrudServiceProxyBase } from '../../../../types/basic/services/proxy/named-id-model-service-proxy-base.basic';

@Injectable({
    providedIn: 'root',
})
export class LessonTemplateService extends NamedIdCrudServiceProxyBase<
    LessonTemplateDto,
    LessonTemplateModel,
    string
> {
    protected override intializeEntityName(): string {
        return `lesson-template`;
    }

    protected override mapToModel(
        iModel: LessonTemplateDto,
    ): LessonTemplateModel {
        return LessonTemplateModel.fromDto(iModel);
    }

    constructor(httpClient: HttpClient) {
        super(httpClient);
    }

    public async getByUserId(
        request: IdRequest,
    ): Promise<RunResult<LessonTemplateModel[]>> {
        let result: RunResult<LessonTemplateModel[]>;

        try {
            const url = `${this.baseUrl}/get-by-user-id`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunResult<LessonTemplateDto[]>>(
                    url,
                    request,
                ),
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
                    result = new RunResult<LessonTemplateModel[]>(
                        error.status,
                        error.message,
                    );
                }
            } else {
                result = new RunResult<LessonTemplateModel[]>(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }

        return result!;
    }
}
