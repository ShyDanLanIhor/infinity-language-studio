import { INamedIdInfo } from '../basic/services/proxy/named-id-model-service-proxy-base.basic';
import { IPersonNamingIdInfo } from '../basic/services/proxy/person-naming-id-model-service-proxy-base.basic';
import { DtoBase } from './basic/base.dto';

export interface LessonDto extends DtoBase {
    name?: string;
    description?: string;
    plannedStartDateTime: Date;
    plannedEndDateTime: Date;
    template?: INamedIdInfo<string>;
    templateId?: string;
    owner: IPersonNamingIdInfo<string>;
    ownerId: string;
    teachers: IPersonNamingIdInfo<string>[];
    students: IPersonNamingIdInfo<string>[];
}
