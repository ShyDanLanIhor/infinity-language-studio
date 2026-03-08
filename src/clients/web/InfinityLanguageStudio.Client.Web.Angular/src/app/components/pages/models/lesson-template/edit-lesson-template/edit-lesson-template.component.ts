import { PersonNamingIdInfo } from './../../../../../../types/basic/services/proxy/person-naming-id-model-service-proxy-base.basic';
import { Component } from '@angular/core';
import {
    FormControl,
    FormGroup,
    ReactiveFormsModule,
    Validators,
} from '@angular/forms';
import { UnderlinedTextInputComponent } from '../../../../shared/input/underlined/underlined-text-input/underlined-text-input.component';
import { UnderlinedMultiSelectOptionInputComponent } from '../../../../shared/input/underlined/underlined-multi-select-option-input/underlined-multi-select-option-input.component';
import { FuturisticAlertType } from '../../../../shared/alert/futuristic-alert/futuristic-alert.component';
import { PersonModel } from '../../../../../../types/models/person.model';
import { OptionEntity } from '../../../../../../types/basic/option-entity.basic';
import { AuthService } from '../../../../../services/auth/auth.service';
import { AppPersonService } from '../../../../../services/models/app-person/app-person.service';
import { ModalService } from '../../../../../services/modal/modal.service';
import { ActivatedRoute, Router } from '@angular/router';
import {
    ROLE_STUDENT,
    ROLE_TEACHER,
} from '../../../../../../types/models/app-role.model';
import { IdRequest } from '../../../../../../types/requests/basic/id.request';
import { LessonTemplateService } from '../../../../../services/models/lesson-template/lesson-template.service';
import { MessageBoxType } from '../../../../../services/modal/components/message-box/message-box.component';
import { DataRequest } from '../../../../../../types/requests/basic/data.request';
import { LessonTemplateModel } from '../../../../../../types/models/lesson-template.model';

@Component({
    selector: 'app-edit-lesson-template',
    imports: [
        ReactiveFormsModule,
        UnderlinedTextInputComponent,
        UnderlinedMultiSelectOptionInputComponent,
    ],
    templateUrl: './edit-lesson-template.component.html',
    styleUrl: './edit-lesson-template.component.css',
})
export class EditLessonTemplateComponent {
    AlertType = FuturisticAlertType;
    lessonTemplateId: string | null = null;
    owner: PersonNamingIdInfo<string> | null = null;

    selectedTeachers: OptionEntity<PersonModel>[] = [];
    teachers: OptionEntity<PersonModel>[] = [];

    selectedStudents: OptionEntity<PersonModel>[] = [];
    students: OptionEntity<PersonModel>[] = [];

    editLessonTemplateForm = new FormGroup({
        name: new FormControl('', Validators.compose([Validators.required])),
        description: new FormControl(
            '',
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
    });

    constructor(
        private authService: AuthService,
        private appPersonService: AppPersonService,
        private lessonTemplateService: LessonTemplateService,
        private modalService: ModalService,
        private route: ActivatedRoute,
        private router: Router,
    ) {}

    async ngOnInit() {
        this.route.queryParams.subscribe(async (params) => {
            this.lessonTemplateId = params['id'];
            if (this.lessonTemplateId) {
                await this.loadLesson(this.lessonTemplateId);
            } else {
                this.router.navigate(['/not-found']);
            }
        });
    }

    async loadLesson(lessonTemplateId: string) {
        const idRequest = new IdRequest(lessonTemplateId);

        const lessonTemplateResult =
            await this.lessonTemplateService.retrieveById(idRequest);
        if (lessonTemplateResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not get lesson template. ${lessonTemplateResult.message ? `Cause: "${lessonTemplateResult.message}"` : ''}`,
            });
            await this.router.navigate(['/not-found']);
            return;
        }

        const lessonTemplate = lessonTemplateResult.value!;

        this.owner = lessonTemplate.owner;
        if (!this.owner) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not get lesson owner`,
            });
            await this.router.navigate(['/not-found']);
            return;
        }

        // Ensure options include any default participants not present in getByRole
        const defaultStudentsAsPersons = (
            lessonTemplate.defaultStudents || []
        ).map((s) => this.mapNamingInfoToPersonModel(s));
        const defaultTeachersAsPersons = (
            lessonTemplate.defaultTeachers || []
        ).map((t) => this.mapNamingInfoToPersonModel(t));

        this.teachers = await this.getAppPersonOptionsByRole(
            ROLE_TEACHER,
            defaultTeachersAsPersons,
        );
        this.students = await this.getAppPersonOptionsByRole(
            ROLE_STUDENT,
            defaultStudentsAsPersons,
        );

        this.selectedStudents = this.students.filter((option) =>
            lessonTemplate.defaultStudents.some(
                (student) => student.id === option.value.id,
            ),
        );

        this.selectedTeachers = this.teachers.filter((option) =>
            lessonTemplate.defaultTeachers.some(
                (teacher) => teacher.id === option.value.id,
            ),
        );

        this.editLessonTemplateForm.patchValue({
            name: lessonTemplate.name,
            description: lessonTemplate.description,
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

    private mapNamingInfoToPersonModel(
        info: PersonNamingIdInfo<string>,
    ): PersonModel {
        const p = new PersonModel();
        (p as any).id = info.id; // ModelBase.id; assign id
        p.nickname = info.nickname;
        p.prefix = info.prefix;
        p.firstName = info.firstName;
        p.middleName = info.middleName;
        p.lastName = info.lastName;
        p.patronymicName = info.patronymicName;
        p.maidenName = info.maidenName;
        p.suffix = info.suffix;
        return p;
    }

    async editLessonTemplate() {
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

        const lessonTemplateModel: LessonTemplateModel =
            new LessonTemplateModel();

        const currentAppPerson = currentAppPersonResult.value!;

        lessonTemplateModel.id = this.lessonTemplateId!;
        lessonTemplateModel.name = this.editLessonTemplateForm.value.name!;
        lessonTemplateModel.description =
            this.editLessonTemplateForm.value.description!;
        lessonTemplateModel.defaultTeachers = this.selectedTeachers.map(
            (option) => new PersonNamingIdInfo(option.value),
        );
        lessonTemplateModel.defaultStudents = this.selectedStudents.map(
            (option) => new PersonNamingIdInfo(option.value),
        );
        lessonTemplateModel.owner = this.owner!;
        lessonTemplateModel.ownerId = this.owner!.id;

        const lessonTemplateRequest: DataRequest<LessonTemplateModel> =
            new DataRequest<LessonTemplateModel>(lessonTemplateModel);

        const lessonTemplateResult = await this.lessonTemplateService.update(
            lessonTemplateRequest,
        );

        if (lessonTemplateResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not edit lesson. ${lessonTemplateResult.message ? `Cause: "${lessonTemplateResult.message}"` : ''}`,
            });
            return;
        }

        await this.router.navigate(['/lesson-template/user-lesson-templates']);
    }
}
