import { Injectable } from '@angular/core';
import { NewsItemDto } from '../../../../types/dtos/news-item.dto';
import { NewsItemModel } from '../../../../types/models/news-item.model';
import { HttpClient } from '@angular/common/http';
import { RunResult } from '../../../../types/outcome-result/run-result.result';
import { IRunResult } from '../../../../types/outcome-result/run-result.interface';
import { firstValueFrom } from 'rxjs';
import { OutresStatus } from '../../../../types/outcome-result/outres-status.enum';
import { IdRequest } from '../../../../types/requests/basic/id.request';
import { NamableIdCrudServiceProxyBase } from '../../../../types/basic/services/proxy/namable-id-model-service-proxy-base.basic';

@Injectable({
    providedIn: 'root',
})
export class NewsItemService extends NamableIdCrudServiceProxyBase<
    NewsItemDto,
    NewsItemModel,
    string
> {
    getByUserId(newsItemsIdRequest: IdRequest<string>) {
        throw new Error('Method not implemented.');
    }
    protected override intializeEntityName(): string {
        return `publication`;
    }

    protected override mapToModel(iModel: NewsItemDto): NewsItemModel {
        return NewsItemModel.fromDto(iModel);
    }

    constructor(httpClient: HttpClient) {
        super(httpClient);
    }

    public async getAllPublished(): Promise<RunResult<NewsItemModel[]>> {
        let result: RunResult<NewsItemModel[]>;

        try {
            const url = `${this.baseUrl}/get-all-published`;
            const data = await firstValueFrom(
                this.httpClient.get<IRunResult<NewsItemDto[]>>(url),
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
                    result = new RunResult<NewsItemModel[]>(
                        error.status,
                        error.message,
                    );
                }
            } else {
                result = new RunResult<NewsItemModel[]>(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }

        return result!;
    }
}
