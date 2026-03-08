import { HttpClient } from '@angular/common/http';
import { ModelBase } from '../../../models/basic/base.model';
import { DtoBase } from '../../../dtos/basic/base.dto';
import { API_SERVICE_ENDPOINT_PREFIX } from '../../../../app/services/service.constant';

export abstract class ModelServiceProxyBase<
    TDto extends DtoBase,
    TModel extends ModelBase,
> {
    private entityNameInternal!: string;

    protected get entityName(): string {
        return this.entityNameInternal;
    }

    protected constructor(protected httpClient: HttpClient) {
        this.entityNameInternal = this.intializeEntityName();
    }

    protected abstract intializeEntityName(): string;

    protected abstract mapToModel(dto: TDto): TModel;

    protected get baseUrl(): string {
        return `${API_SERVICE_ENDPOINT_PREFIX}/${this.entityName}`;
    }
}
