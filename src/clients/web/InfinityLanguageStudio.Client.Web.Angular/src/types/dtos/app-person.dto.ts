import { INamedIdInfo } from '../basic/services/proxy/named-id-model-service-proxy-base.basic';
import { PersonDto } from './person.dto';

export interface AppPersonDto extends PersonDto {
    user?: INamedIdInfo<string>;
    userId: string;
}
