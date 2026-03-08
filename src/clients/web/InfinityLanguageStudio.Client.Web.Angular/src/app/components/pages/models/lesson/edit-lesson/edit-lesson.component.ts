import { Component } from '@angular/core';
import {
    FormControl,
    FormGroup,
    ReactiveFormsModule,
    Validators,
} from '@angular/forms';
import { UnderlinedTextInputComponent } from '../../../../shared/input/underlined/underlined-text-input/underlined-text-input.component';
import { UnderlinedDatetimeLocalInputComponent } from '../../../../shared/input/underlined/underlined-datetime-local-input/underlined-datetime-local-input.component';
import { UnderlinedMultiSelectOptionInputComponent } from '../../../../shared/input/underlined/underlined-multi-select-option-input/underlined-multi-select-option-input.component';
import {
    FuturisticAlertComponent,
    FuturisticAlertType,
} from '../../../../shared/alert/futuristic-alert/futuristic-alert.component';
import { OptionEntity } from '../../../../../../types/basic/option-entity.basic';
import { PersonModel } from '../../../../../../types/models/person.model';
import { AuthService } from '../../../../../services/auth/auth.service';
import { AppPersonService } from '../../../../../services/models/app-person/app-person.service';
import { LessonService } from '../../../../../services/models/lesson/lesson.service';
import { ValidatorsService } from '../../../../../services/validators/validators.service';
import { ActivatedRoute, Router } from '@angular/router';
import { ModalService } from '../../../../../services/modal/modal.service';
import {
    ROLE_STUDENT,
    ROLE_TEACHER,
} from '../../../../../../types/models/app-role.model';
import { IdRequest } from '../../../../../../types/requests/basic/id.request';
import { MessageBoxType } from '../../../../../services/modal/components/message-box/message-box.component';
import { DataRequest } from '../../../../../../types/requests/basic/data.request';
import { LessonModel } from '../../../../../../types/models/lesson.model';
import { NamedIdInfo } from '../../../../../../types/basic/services/proxy/named-id-model-service-proxy-base.basic';
import { PersonNamingIdInfo } from '../../../../../../types/basic/services/proxy/person-naming-id-model-service-proxy-base.basic';

@Component({
    selector: 'app-edit-lesson',
    imports: [
        ReactiveFormsModule,
        UnderlinedTextInputComponent,
        UnderlinedDatetimeLocalInputComponent,
        UnderlinedMultiSelectOptionInputComponent,
        FuturisticAlertComponent,
    ],
    templateUrl: './edit-lesson.component.html',
    styleUrl: './edit-lesson.component.css',
})
export class EditLessonComponent {
    AlertType = FuturisticAlertType;
    lessonId: string | null = null;
    template: NamedIdInfo<string> | null = null;
    owner: PersonNamingIdInfo<string> | null = null;

    selectedTeachers: OptionEntity<PersonModel>[] = [];
    teachers: OptionEntity<PersonModel>[] = [];

    selectedStudents: OptionEntity<PersonModel>[] = [];
    students: OptionEntity<PersonModel>[] = [];

    editLessonForm = new FormGroup(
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
        private validators: ValidatorsService,
        private modalService: ModalService,
        private route: ActivatedRoute,
        private router: Router,
    ) {}

    async ngOnInit() {
        this.route.queryParams.subscribe(async (params) => {
            this.lessonId = params['id'];
            if (this.lessonId) {
                await this.loadLesson(this.lessonId);
            } else {
                this.router.navigate(['/not-found']);
            }
        });
    }

    async loadLesson(lessonId: string) {
        const idRequest = new IdRequest(lessonId);

        const lessonResult = await this.lessonService.retrieveById(idRequest);
        if (lessonResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not get lesson. ${lessonResult.message ? `Cause: "${lessonResult.message}"` : ''}`,
            });
            await this.router.navigate(['/not-found']);
            return;
        }

        const lesson = lessonResult.value!;

        this.template = lesson.template || null;

        this.owner = lesson.owner;
        if (!this.owner) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not get lesson owner`,
            });
            await this.router.navigate(['/not-found']);
            return;
        }

        // Ensure options contain any lesson participants that might be missing from getByRole
        this.teachers = await this.getAppPersonOptionsByRole(
            ROLE_TEACHER,
            lesson.teachers,
        );
        this.students = await this.getAppPersonOptionsByRole(
            ROLE_STUDENT,
            lesson.students,
        );

        this.selectedStudents = this.students.filter((option) =>
            lesson.students.some((student) => student.id === option.value.id),
        );

        this.selectedTeachers = this.teachers.filter((option) =>
            lesson.teachers.some((teacher) => teacher.id === option.value.id),
        );

        this.editLessonForm.patchValue({
            name: lesson.name,
            comment: lesson.description,
            plannedStartDateTime: lesson.plannedStartDateTime!,
            plannedEndDateTime: lesson.plannedEndDateTime!,
            selectedStudents: this.selectedStudents,
            selectedTeachers: this.selectedTeachers,
        });
    }

    async getAppPersonOptionsByRole(
        role: string,
        includePersons: PersonModel[] = [],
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

        // Merge includePersons to ensure options contain any people referenced by the model
        const mergedById = new Map<string, PersonModel>();
        (includePersons || []).forEach((p) => mergedById.set(p.id, p));
        appPeople.forEach((p) => mergedById.set(p.id, p));
        const mergedPeople = Array.from(mergedById.values());

        var options = mergedPeople.map((appPerson) => {
            const option: OptionEntity<PersonModel> = {
                value: appPerson,
                display: appPerson.fullName,
            };

            return option;
        });

        return options;
    }

    async editLesson() {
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
                message: `Could not get current user. ${currentAppPersonResult.message ? `Cause: "${currentAppPersonResult.message}"` : ''}`,
            });
            return;
        }

        const lessonModel: LessonModel = new LessonModel();

        const currentAppPerson = currentAppPersonResult.value!;

        lessonModel.id = this.lessonId!;
        lessonModel.name = this.editLessonForm.value.name!;
        lessonModel.description =
            this.editLessonForm.value.comment || undefined;
        lessonModel.plannedStartDateTime =
            this.editLessonForm.value.plannedStartDateTime!;
        lessonModel.plannedEndDateTime =
            this.editLessonForm.value.plannedEndDateTime!;
        lessonModel.teachers = this.selectedTeachers.map(
            (option) => option.value,
        );
        lessonModel.students = this.selectedStudents.map(
            (option) => option.value,
        );
        lessonModel.template = this.template || null!;
        lessonModel.templateId = this.template?.id || null!;
        lessonModel.owner = this.owner!;
        lessonModel.ownerId = this.owner!.id;

        const lessonRequest: DataRequest<LessonModel> =
            new DataRequest<LessonModel>(lessonModel);

        const lessonResult = await this.lessonService.update(lessonRequest);

        if (lessonResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not edit lesson. ${lessonResult.message ? `Cause: "${lessonResult.message}"` : ''}`,
            });
            return;
        }

        await this.router.navigate(['/lesson/user-lessons']);
    }
}
