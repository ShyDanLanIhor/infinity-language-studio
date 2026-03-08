import { Component } from '@angular/core';
import {
    FuturisticAlertComponent,
    FuturisticAlertType,
} from '../../../../shared/alert/futuristic-alert/futuristic-alert.component';
import {
    FormControl,
    FormGroup,
    ReactiveFormsModule,
    Validators,
} from '@angular/forms';
import { AuthService } from '../../../../../services/auth/auth.service';
import { AppUserService } from '../../../../../services/models/app-user/app-user.service';
import { AppPersonService } from '../../../../../services/models/app-person/app-person.service';
import { ModalService } from '../../../../../services/modal/modal.service';
import { MessageBoxType } from '../../../../../services/modal/components/message-box/message-box.component';
import { IdRequest } from '../../../../../../types/requests/basic/id.request';
import { AppPersonModel } from '../../../../../../types/models/app-person.model';
import { UnderlinedTextInputComponent } from '../../../../shared/input/underlined/underlined-text-input/underlined-text-input.component';
import { Router } from '@angular/router';
import { DataRequest } from '../../../../../../types/requests/basic/data.request';
import { NamedIdInfo } from '../../../../../../types/basic/services/proxy/named-id-model-service-proxy-base.basic';

@Component({
    selector: 'app-edit-app-person',
    imports: [
        ReactiveFormsModule,
        UnderlinedTextInputComponent,
        FuturisticAlertComponent,
    ],
    templateUrl: './edit-app-person.component.html',
    styleUrl: './edit-app-person.component.css',
})
export class EditAppPersonComponent {
    AlertType = FuturisticAlertType;

    editAppPersonForm = new FormGroup({
        lastName: new FormControl(
            '',
            Validators.compose([
                Validators.required,
                Validators.pattern('[a-zA-Z0-9]+'),
            ]),
        ),
        firstName: new FormControl(
            '',
            Validators.compose([
                Validators.required,
                Validators.pattern('[a-zA-Z0-9]+'),
            ]),
        ),
        patronymicName: new FormControl(
            '',
            Validators.compose([Validators.pattern('[a-zA-Z0-9]+')]),
        ),
    });

    constructor(
        private authService: AuthService,
        private appUserService: AppUserService,
        private appPersonService: AppPersonService,
        private modalService: ModalService,
        private router: Router,
    ) {}

    async ngOnInit() {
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

        const currentAppPersonIdRequest = new IdRequest(currentUser.id);

        const currentAppPersonResult = await this.appPersonService.getByUserId(
            currentAppPersonIdRequest,
        );

        if (currentAppPersonResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not get person by user. ${currentAppPersonResult.message ? `Cause: "${currentAppPersonResult.message}"` : ''}`,
            });
            await this.router.navigate(['/not-found']);
            return;
        }

        const currentAppPerson = currentAppPersonResult.value;

        this.editAppPersonForm.patchValue({
            lastName: currentAppPerson!.lastName,
            firstName: currentAppPerson!.firstName,
            patronymicName: currentAppPerson!.patronymicName,
        });
    }

    async editAppPerson() {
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

        const currentAppUserResult = await this.appUserService.retrieveById(
            currentAppUserIdRequest,
        );

        if (currentAppUserResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not update person. ${currentAppUserResult.message ? `Cause: "${currentAppUserResult.message}"` : ''}`,
            });
            return;
        }

        const currentAppUser = currentAppUserResult.value!;

        const appPersonModel: AppPersonModel = new AppPersonModel();

        appPersonModel.id = currentAppUser.person!.id;
        appPersonModel.lastName = this.editAppPersonForm.value.lastName!;
        appPersonModel.firstName = this.editAppPersonForm.value.firstName!;
        appPersonModel.patronymicName =
            this.editAppPersonForm.value.patronymicName!;
        currentAppUser.person = null!;
        appPersonModel.user = new NamedIdInfo({
            id: currentAppUser.id,
            name: currentAppUser.userName!,
        });
        appPersonModel.userId = currentAppUser.id;

        const appPersonRequest: DataRequest<AppPersonModel> =
            new DataRequest<AppPersonModel>(appPersonModel);

        const appPersonResult =
            await this.appPersonService.update(appPersonRequest);

        if (appPersonResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not update person. ${appPersonResult.message ? `Cause: "${appPersonResult.message}"` : ''}`,
            });
            return;
        }

        await this.router.navigate(['/profile']);
    }
}
