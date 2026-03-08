import { IPersonNamingIdInfo } from '../basic/services/proxy/person-naming-id-model-service-proxy-base.basic';
import { DtoBase } from './basic/base.dto';

export interface AppUserDto extends DtoBase {
    person?: IPersonNamingIdInfo<string>;
    userName?: string;
    email?: string;
    emailConfirmed: boolean;
    isRolesLoaded: boolean;
    roles: string[];
}
