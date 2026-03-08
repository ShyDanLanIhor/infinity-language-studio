import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CommunityModel } from '../../../../types/models/community.model';
import { CommunityDto } from '../../../../types/dtos/community.dto';
import { NamedIdCrudServiceProxyBase } from '../../../../types/basic/services/proxy/named-id-model-service-proxy-base.basic';

@Injectable({
    providedIn: 'root',
})
export class CommunityService extends NamedIdCrudServiceProxyBase<
    CommunityDto,
    CommunityModel,
    string
> {
    protected override intializeEntityName(): string {
        return `learning-group`;
    }

    protected override mapToModel(iModel: CommunityDto): CommunityModel {
        return CommunityModel.fromDto(iModel);
    }

    constructor(httpClient: HttpClient) {
        super(httpClient);
    }
}
