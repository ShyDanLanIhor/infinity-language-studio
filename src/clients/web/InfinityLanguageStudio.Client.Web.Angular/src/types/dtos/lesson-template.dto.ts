import { IPersonNamingIdInfo } from '../basic/services/proxy/person-naming-id-model-service-proxy-base.basic';
import { DtoBase } from './basic/base.dto';

export interface LessonTemplateDto extends DtoBase {
    name: string;
    description?: string;
    owner: IPersonNamingIdInfo<string>;
    ownerId: string;
    defaultTeachers: IPersonNamingIdInfo<string>[];
    defaultStudents: IPersonNamingIdInfo<string>[];
}
