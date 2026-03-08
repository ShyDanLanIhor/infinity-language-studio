import { PersonNamingIdInfo } from './../basic/services/proxy/person-naming-id-model-service-proxy-base.basic';
import { LessonTemplateDto } from '../dtos/lesson-template.dto';
import { ModelBase } from './basic/base.model';
import { LessonModel } from './lesson.model';

export class LessonTemplateModel
    extends ModelBase
    implements LessonTemplateDto
{
    public name: string;
    public description?: string;
    public owner!: PersonNamingIdInfo<string>;
    public ownerId!: string;
    public defaultTeachers: PersonNamingIdInfo<string>[] = [];
    public defaultStudents: PersonNamingIdInfo<string>[] = [];

    constructor() {
        super();
        this.name = '';
    }

    createLesson(): LessonModel {
        const lesson = new LessonModel();
        lesson.name = this.name;
        lesson.teachers = this.defaultTeachers;
        lesson.students = this.defaultStudents;
        return lesson;
    }

    public static override fromDto(
        dto: LessonTemplateDto,
    ): LessonTemplateModel {
        const lessonTemplate = new LessonTemplateModel();
        lessonTemplate.id = dto.id;
        lessonTemplate.name = dto.name;
        lessonTemplate.description = dto.description;

        if (dto.owner) {
            lessonTemplate.owner = new PersonNamingIdInfo(dto.owner);
        }
        lessonTemplate.ownerId = dto.ownerId;

        lessonTemplate.defaultTeachers = Array.isArray(dto.defaultTeachers)
            ? dto.defaultTeachers.map(
                  (teacher) => new PersonNamingIdInfo(teacher),
              )
            : [];
        lessonTemplate.defaultStudents = Array.isArray(dto.defaultStudents)
            ? dto.defaultStudents.map(
                  (student) => new PersonNamingIdInfo(student),
              )
            : [];

        return lessonTemplate;
    }
}
