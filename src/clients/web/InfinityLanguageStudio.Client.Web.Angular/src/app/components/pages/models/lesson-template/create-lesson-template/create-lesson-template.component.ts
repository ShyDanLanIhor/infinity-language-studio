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
import { OptionEntity } from '../../../../../../types/basic/option-entity.basic';
import { PersonModel } from '../../../../../../types/models/person.model';
import { AuthService } from '../../../../../services/auth/auth.service';
import { AppPersonService } from '../../../../../services/models/app-person/app-person.service';
import { LessonTemplateService } from '../../../../../services/models/lesson-template/lesson-template.service';
import { ModalService } from '../../../../../services/modal/modal.service';
import {
    ROLE_STUDENT,
    ROLE_TEACHER,
} from '../../../../../../types/models/app-role.model';
import { DataRequest } from '../../../../../../types/requests/basic/data.request';
import { MessageBoxType } from '../../../../../services/modal/components/message-box/message-box.component';
import { IdRequest } from '../../../../../../types/requests/basic/id.request';
import { LessonTemplateModel } from '../../../../../../types/models/lesson-template.model';
import { Router } from '@angular/router';
import { PersonNamingIdInfo } from '../../../../../../types/basic/services/proxy/person-naming-id-model-service-proxy-base.basic';

@Component({
    selector: 'app-create-lesson-template',
    imports: [
        ReactiveFormsModule,
        UnderlinedTextInputComponent,
        UnderlinedMultiSelectOptionInputComponent,
    ],
    templateUrl: './create-lesson-template.component.html',
    styleUrl: './create-lesson-template.component.css',
})
export class CreateLessonTemplateComponent {
    AlertType = FuturisticAlertType;

    selectedTeachers: OptionEntity<PersonModel>[] = [];
    teachers: OptionEntity<PersonModel>[] = [];

    selectedStudents: OptionEntity<PersonModel>[] = [];
    students: OptionEntity<PersonModel>[] = [];

    createLessonTemplateForm = new FormGroup({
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
        private router: Router,
    ) {}

    async ngOnInit() {
        this.teachers = await this.getAppPersonOptionsByRole(ROLE_TEACHER);
        this.students = await this.getAppPersonOptionsByRole(ROLE_STUDENT);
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

    async createLessonTemplate() {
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

        const lessonTemplateModel: LessonTemplateModel =
            new LessonTemplateModel();

        const currentAppPerson = currentAppPersonResult.value!;

        lessonTemplateModel.name = this.createLessonTemplateForm.value.name!;
        lessonTemplateModel.description =
            this.createLessonTemplateForm.value.description!;
        lessonTemplateModel.defaultTeachers = this.selectedTeachers.map(
            (option) => new PersonNamingIdInfo(option.value),
        );
        lessonTemplateModel.defaultStudents = this.selectedStudents.map(
            (option) => new PersonNamingIdInfo(option.value),
        );
        lessonTemplateModel.owner = currentAppPerson;
        lessonTemplateModel.ownerId = currentAppPerson.id;

        const lessonTemplateRequest: DataRequest<LessonTemplateModel> =
            new DataRequest<LessonTemplateModel>(lessonTemplateModel);

        const lessonTemplateResult = await this.lessonTemplateService.create(
            lessonTemplateRequest,
        );

        if (lessonTemplateResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not create lesson template. ${lessonTemplateResult.message ? `Cause: "${lessonTemplateResult.message}"` : ''}`,
            });
            return;
        }

        await this.router.navigate(['/lesson-template/user-lesson-templates']);
    }
}
