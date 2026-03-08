import { IPersonNamingIdInfo } from '../basic/services/proxy/person-naming-id-model-service-proxy-base.basic';
import { DtoBase } from './basic/base.dto';

export interface PersonDto extends DtoBase, IPersonNamingIdInfo<string> {
    nickname?: string;
    prefix?: string;
    firstName?: string;
    middleName?: string;
    lastName?: string;
    patronymicName?: string;
    maidenName?: string;
    suffix?: string;
}
