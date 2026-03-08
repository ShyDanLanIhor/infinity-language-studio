import { PersonNamingIdInfo } from '../basic/services/proxy/person-naming-id-model-service-proxy-base.basic';
import { CommunityDto } from '../dtos/community.dto';
import { ModelBase } from './basic/base.model';

export class CommunityModel extends ModelBase implements CommunityDto {
    public name: string;
    public description?: string;
    public teachers: PersonNamingIdInfo<string>[] = [];
    public students: PersonNamingIdInfo<string>[] = [];

    constructor() {
        super();
        this.name = '';
    }

    public static override fromDto(dto: CommunityDto): CommunityModel {
        const community = new CommunityModel();
        community.id = dto.id;
        community.name = dto.name;
        community.description = dto.description;

        community.teachers = dto.teachers.map(
            (teacher) => new PersonNamingIdInfo(teacher),
        );
        community.students = dto.students.map(
            (student) => new PersonNamingIdInfo(student),
        );

        return community;
    }
}
