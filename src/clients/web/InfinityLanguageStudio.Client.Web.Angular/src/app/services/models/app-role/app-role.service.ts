import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { AppRoleModel } from '../../../../types/models/app-role.model';
import { AppRoleDto } from '../../../../types/dtos/app-role.dto';
import { IdCrudServiceProxyBase } from '../../../../types/basic/services/proxy/id-model-service-proxy-base.basic';

@Injectable({
    providedIn: 'root',
})
export class AppRoleService extends IdCrudServiceProxyBase<
    AppRoleDto,
    AppRoleModel,
    string
> {
    protected override intializeEntityName(): string {
        return `app-role`;
    }

    protected override mapToModel(iModel: AppRoleDto): AppRoleModel {
        return AppRoleModel.fromDto(iModel);
    }

    constructor(httpClient: HttpClient) {
        super(httpClient);
    }
}
