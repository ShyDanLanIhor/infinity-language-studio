import { NamedIdInfo } from '../basic/services/proxy/named-id-model-service-proxy-base.basic';
import { PersonNamingIdInfo } from '../basic/services/proxy/person-naming-id-model-service-proxy-base.basic';
import { LessonDto } from '../dtos/lesson.dto';
import { ModelBase } from './basic/base.model';

enum LessonState {
    Unspecified = 'Unspecified',
    Planned = 'Planned',
    InProgress = 'In progress',
    Completed = 'Completed',
}

export class LessonModel extends ModelBase implements LessonDto {
    public name?: string;
    public description?: string;
    public plannedStartDateTime: Date;
    public plannedEndDateTime: Date;
    public template?: NamedIdInfo<string>;
    public templateId?: string;
    public owner!: PersonNamingIdInfo<string>;
    public ownerId!: string;
    public teachers: PersonNamingIdInfo<string>[] = [];
    public students: PersonNamingIdInfo<string>[] = [];

    constructor() {
        super();
        this.name = '';
        this.plannedStartDateTime = new Date();
        this.plannedEndDateTime = new Date();
    }

    public get state(): LessonState {
        const now = new Date();

        if (!this.plannedStartDateTime || !this.plannedEndDateTime) {
            return LessonState.Unspecified;
        }

        if (now < this.plannedStartDateTime) {
            return LessonState.Planned;
        }

        if (now >= this.plannedStartDateTime && now < this.plannedEndDateTime) {
            return LessonState.InProgress;
        }

        if (now >= this.plannedEndDateTime) {
            return LessonState.Completed;
        }

        return LessonState.Unspecified;
    }

    public static override fromDto(dto: LessonDto): LessonModel {
        const lesson = new LessonModel();
        lesson.id = dto.id;
        lesson.name = dto.name;
        lesson.description = dto.description;
        lesson.plannedStartDateTime = new Date(dto.plannedStartDateTime);
        lesson.plannedEndDateTime = new Date(dto.plannedEndDateTime);

        if (dto.template) {
            lesson.template = new NamedIdInfo(dto.template);
        }
        lesson.templateId = dto.templateId;

        if (dto.owner) {
            lesson.owner = new PersonNamingIdInfo(dto.owner);
        }
        lesson.ownerId = dto.ownerId;

        lesson.teachers = Array.isArray(dto.teachers)
            ? dto.teachers.map((teacher) => new PersonNamingIdInfo(teacher))
            : [];
        lesson.students = Array.isArray(dto.students)
            ? dto.students.map((student) => new PersonNamingIdInfo(student))
            : [];

        return lesson;
    }
}
