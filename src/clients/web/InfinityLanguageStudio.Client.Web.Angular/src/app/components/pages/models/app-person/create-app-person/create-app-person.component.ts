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
import { UnderlinedTextInputComponent } from '../../../../shared/input/underlined/underlined-text-input/underlined-text-input.component';
import { AuthService } from '../../../../../services/auth/auth.service';
import { ModalService } from '../../../../../services/modal/modal.service';
import { AppPersonModel } from '../../../../../../types/models/app-person.model';
import { MessageBoxType } from '../../../../../services/modal/components/message-box/message-box.component';
import { AppPersonService } from '../../../../../services/models/app-person/app-person.service';
import { IdRequest } from '../../../../../../types/requests/basic/id.request';
import { AppUserService } from '../../../../../services/models/app-user/app-user.service';
import { Router } from '@angular/router';
import { DataRequest } from '../../../../../../types/requests/basic/data.request';
import { NamedIdInfo } from '../../../../../../types/basic/services/proxy/named-id-model-service-proxy-base.basic';

@Component({
    selector: 'app-create-app-person',
    imports: [
        ReactiveFormsModule,
        UnderlinedTextInputComponent,
        FuturisticAlertComponent,
    ],
    templateUrl: './create-app-person.component.html',
    styleUrl: './create-app-person.component.css',
})
export class CreateAppPersonComponent {
    AlertType = FuturisticAlertType;

    createAppPersonForm = new FormGroup({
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

    async createAppPerson() {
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
                message: `Could not create person. ${currentAppUserResult.message ? `Cause: "${currentAppUserResult.message}"` : ''}`,
            });
            return;
        }

        const currentAppUser = currentAppUserResult.value!;

        const appPersonModel: AppPersonModel = new AppPersonModel();

        appPersonModel.lastName = this.createAppPersonForm.value.lastName!;
        appPersonModel.firstName = this.createAppPersonForm.value.firstName!;
        appPersonModel.patronymicName =
            this.createAppPersonForm.value.patronymicName!;
        currentAppUser.person = null!;
        appPersonModel.user = new NamedIdInfo({
            id: currentAppUser.id,
            name: currentAppUser.userName!,
        });
        appPersonModel.userId = currentAppUser.id;

        const appPersonRequest: DataRequest<AppPersonModel> =
            new DataRequest<AppPersonModel>(appPersonModel);

        const appPersonResult =
            await this.appPersonService.create(appPersonRequest);

        if (appPersonResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not create person. ${appPersonResult.message ? `Cause: "${appPersonResult.message}"` : ''}`,
            });
            return;
        }

        await this.router.navigate(['/profile']);
    }
}
