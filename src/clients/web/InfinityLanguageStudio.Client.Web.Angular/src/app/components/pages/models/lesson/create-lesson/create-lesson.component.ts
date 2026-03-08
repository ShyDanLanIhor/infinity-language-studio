import { Component } from '@angular/core';
import {
    FormControl,
    FormGroup,
    ReactiveFormsModule,
    Validators,
} from '@angular/forms';
import { UnderlinedTextInputComponent } from '../../../../shared/input/underlined/underlined-text-input/underlined-text-input.component';
import {
    FuturisticAlertComponent,
    FuturisticAlertType,
} from '../../../../shared/alert/futuristic-alert/futuristic-alert.component';
import { AuthService } from '../../../../../services/auth/auth.service';
import { AppPersonService } from '../../../../../services/models/app-person/app-person.service';
import { ModalService } from '../../../../../services/modal/modal.service';
import { MessageBoxType } from '../../../../../services/modal/components/message-box/message-box.component';
import { IdRequest } from '../../../../../../types/requests/basic/id.request';
import { LessonModel } from '../../../../../../types/models/lesson.model';
import { LessonService } from '../../../../../services/models/lesson/lesson.service';
import { UnderlinedDatetimeLocalInputComponent } from '../../../../shared/input/underlined/underlined-datetime-local-input/underlined-datetime-local-input.component';
import { OptionEntity } from '../../../../../../types/basic/option-entity.basic';
import { UnderlinedMultiSelectOptionInputComponent } from '../../../../shared/input/underlined/underlined-multi-select-option-input/underlined-multi-select-option-input.component';
import { PersonModel } from '../../../../../../types/models/person.model';
import { DataRequest } from '../../../../../../types/requests/basic/data.request';
import {
    ROLE_STUDENT,
    ROLE_TEACHER,
} from '../../../../../../types/models/app-role.model';
import { ValidatorsService } from '../../../../../services/validators/validators.service';
import { ActivatedRoute, Router } from '@angular/router';
import { LessonTemplateService } from '../../../../../services/models/lesson-template/lesson-template.service';
import { LessonTemplateModel } from '../../../../../../types/models/lesson-template.model';
import { PersonNamingIdInfo } from '../../../../../../types/basic/services/proxy/person-naming-id-model-service-proxy-base.basic';
import { NamedIdInfo } from '../../../../../../types/basic/services/proxy/named-id-model-service-proxy-base.basic';

@Component({
    selector: 'app-create-lesson',
    imports: [
        ReactiveFormsModule,
        UnderlinedTextInputComponent,
        UnderlinedDatetimeLocalInputComponent,
        UnderlinedMultiSelectOptionInputComponent,
        FuturisticAlertComponent,
    ],
    templateUrl: './create-lesson.component.html',
    styleUrl: './create-lesson.component.css',
})
export class CreateLessonComponent {
    AlertType = FuturisticAlertType;
    templateId: string | null = null;
    template: LessonTemplateModel | null = null;

    selectedTeachers: OptionEntity<PersonNamingIdInfo<string>>[] = [];
    teachers: OptionEntity<PersonNamingIdInfo<string>>[] = [];

    selectedStudents: OptionEntity<PersonNamingIdInfo<string>>[] = [];
    students: OptionEntity<PersonNamingIdInfo<string>>[] = [];

    createLessonForm = new FormGroup(
        {
            name: new FormControl(
                '',
                Validators.compose([Validators.required]),
            ),
            comment: new FormControl('', Validators.compose([])),
            plannedStartDateTime: new FormControl<Date>(
                null!,
                Validators.compose([Validators.required]),
            ),
            plannedEndDateTime: new FormControl<Date>(
                null!,
                Validators.compose([Validators.required]),
            ),
            selectedTeachers: new FormControl(
                this.selectedTeachers,
                Validators.compose([]),
            ),
            selectedStudents: new FormControl(
                this.selectedStudents,
                Validators.compose([]),
            ),
        },
        {
            validators: [
                this.validators
                    .dateLessThan('plannedStartDateTime', 'plannedEndDateTime')
                    .withName('plannedStartDateTimeShouldBeBeforeEndDateTime'),
            ],
        },
    );

    constructor(
        private authService: AuthService,
        private appPersonService: AppPersonService,
        private lessonService: LessonService,
        private lessonTemplateService: LessonTemplateService,
        private validators: ValidatorsService,
        private modalService: ModalService,
        private route: ActivatedRoute,
        private router: Router,
    ) {}

    async ngOnInit() {
        this.teachers = await this.getAppPersonOptionsByRole(ROLE_TEACHER);
        this.students = await this.getAppPersonOptionsByRole(ROLE_STUDENT);

        this.route.queryParams.subscribe((params) => {
            this.templateId = params['templateId'];
            if (this.templateId) {
                this.loadTemplate(this.templateId);
            }
        });
    }

    async loadTemplate(templateId: string) {
        const idRequest = new IdRequest(templateId);

        const templateResult =
            await this.lessonTemplateService.retrieveById(idRequest);
        if (templateResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not get lesson. ${templateResult.message ? `Cause: "${templateResult.message}"` : ''}`,
            });
            await this.router.navigate(['/not-found']);
            return;
        }

        this.template = templateResult.value!;

        this.selectedStudents = this.students.filter((option) => {
            return this.template?.defaultStudents.some(
                (student) => student.id == option.value.id,
            );
        });

        this.selectedTeachers = this.teachers.filter((option) => {
            return this.template?.defaultTeachers.some(
                (teacher) => teacher.id == option.value.id,
            );
        });

        this.createLessonForm.patchValue({
            selectedStudents: this.selectedStudents,
            selectedTeachers: this.selectedTeachers,
        });
    }

    async getAppPersonOptionsByRole(
        role: string,
    ): Promise<OptionEntity<PersonModel>[]> {
        var request = new DataRequest(role);

        var appPeopleResult = await this.appPersonService.getByRole(request);

        if (appPeopleResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not get people by role "${role}"`,
            });
            await this.router.navigate(['/not-found']);
            return [];
        }

        var appPeople = appPeopleResult.value || [];

        var options = appPeople.map((appPerson) => {
            const option: OptionEntity<PersonModel> = {
                value: appPerson,
                display: appPerson.fullName,
            };
            return option;
        });

        return options;
    }

    async createLesson() {
        const currentUser = this.authService.currentUser;

        if (!currentUser) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Info,
                title: 'Information',
                message: `Session ended`,
            });
            await this.router.navigate(['/']);
            return;
        }

        const currentAppUserIdRequest = new IdRequest(currentUser.id);

        const currentAppPersonResult = await this.appPersonService.getByUserId(
            currentAppUserIdRequest,
        );

        if (currentAppPersonResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not find user person`,
            });
            return;
        }

        const lessonModel: LessonModel = new LessonModel();

        const currentAppPerson = currentAppPersonResult.value!;

        lessonModel.name = this.createLessonForm.value.name!;
        lessonModel.description =
            this.createLessonForm.value.comment || undefined;
        lessonModel.plannedStartDateTime =
            this.createLessonForm.value.plannedStartDateTime!;
        lessonModel.plannedEndDateTime =
            this.createLessonForm.value.plannedEndDateTime!;
        lessonModel.teachers = this.selectedTeachers.map(
            (option) => new PersonNamingIdInfo(option.value),
        );
        lessonModel.students = this.selectedStudents.map(
            (option) => new PersonNamingIdInfo(option.value),
        );
        lessonModel.owner = currentAppPerson;
        lessonModel.ownerId = currentAppPerson.id;
        lessonModel.template = this.template
            ? new NamedIdInfo(this.template)
            : undefined;
        lessonModel.templateId = this.template?.id;

        const lessonRequest: DataRequest<LessonModel> =
            new DataRequest<LessonModel>(lessonModel);

        const lessonResult = await this.lessonService.create(lessonRequest);

        if (lessonResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not create lesson. ${lessonResult.message ? `Cause: "${lessonResult.message}"` : ''}`,
            });
            return;
        }

        await this.router.navigate(['/lesson/user-lessons']);
    }
}
