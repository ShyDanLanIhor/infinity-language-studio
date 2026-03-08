import { IPersonNamingIdInfo } from '../basic/services/proxy/person-naming-id-model-service-proxy-base.basic';
import { DtoBase } from './basic/base.dto';

export interface CommunityDto extends DtoBase, INamed {
    name: string;
    description?: string;
    teachers: IPersonNamingIdInfo<string>[];
    students: IPersonNamingIdInfo<string>[];
}
