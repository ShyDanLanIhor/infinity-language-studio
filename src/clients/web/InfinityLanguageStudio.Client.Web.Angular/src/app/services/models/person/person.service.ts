import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { PersonModel } from '../../../../types/models/person.model';
import { PersonDto } from '../../../../types/dtos/person.dto';
import { PersonNamingIdCrudServiceProxyBase } from '../../../../types/basic/services/proxy/person-naming-id-model-service-proxy-base.basic';

@Injectable({
    providedIn: 'root',
})
export class PersonService extends PersonNamingIdCrudServiceProxyBase<
    PersonDto,
    PersonModel,
    string
> {
    protected override intializeEntityName(): string {
        return `person`;
    }

    protected override mapToModel(iModel: PersonDto): PersonModel {
        return PersonModel.fromDto(iModel);
    }

    constructor(httpClient: HttpClient) {
        super(httpClient);
    }
}
