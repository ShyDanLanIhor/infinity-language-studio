import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { AppUserModel } from '../../../../types/models/app-user.model';
import { AppUserDto } from '../../../../types/dtos/app-user.dto';
import { ProvidedNameIdCrudServiceProxyBase } from '../../../../types/basic/services/proxy/provided-name-id-model-service-proxy-base.basic';

@Injectable({
    providedIn: 'root',
})
export class AppUserService extends ProvidedNameIdCrudServiceProxyBase<
    AppUserDto,
    AppUserModel,
    string
> {
    protected override intializeEntityName(): string {
        return `app-user`;
    }

    protected override mapToModel(iModel: AppUserDto): AppUserModel {
        return AppUserModel.fromDto(iModel);
    }

    constructor(httpClient: HttpClient) {
        super(httpClient);
    }
}
