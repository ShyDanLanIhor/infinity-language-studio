import { Component } from '@angular/core';
import {
    FormControl,
    FormGroup,
    ReactiveFormsModule,
    Validators,
} from '@angular/forms';
import { UnderlinedEmailInputComponent } from '../../../shared/input/underlined/underlined-email-input/underlined-email-input.component';
import {
    FuturisticAlertComponent,
    FuturisticAlertType,
} from '../../../shared/alert/futuristic-alert/futuristic-alert.component';
import { ForgotPasswordModel } from '../../../../../types/models/auth/forgot-password.model';
import { DataRequest } from '../../../../../types/requests/basic/data.request';
import { MessageBoxType } from '../../../../services/modal/components/message-box/message-box.component';
import { AccountService } from '../../../../services/account/account.service';
import { ModalService } from '../../../../services/modal/modal.service';
import { Router } from '@angular/router';

@Component({
    selector: 'app-forgot-password',
    standalone: true,
    imports: [
        ReactiveFormsModule,
        UnderlinedEmailInputComponent,
        FuturisticAlertComponent,
    ],
    templateUrl: './forgot-password.component.html',
    styleUrl: './forgot-password.component.css',
})
export class ForgotPasswordComponent {
    AlertType = FuturisticAlertType;

    forgotPasswordForm = new FormGroup({
        email: new FormControl('', [Validators.required, Validators.email]),
    });

    constructor(
        private accountService: AccountService,
        private modalService: ModalService,
        private router: Router,
    ) {}

    async forgotPassword() {
        const forgotPasswordModel: ForgotPasswordModel =
            new ForgotPasswordModel(this.forgotPasswordForm.value.email!);

        const forgotPasswordRequest: DataRequest<ForgotPasswordModel> =
            new DataRequest<ForgotPasswordModel>(forgotPasswordModel);

        const forgotPasswordResult = await this.accountService.forgotPassword(
            forgotPasswordRequest,
        );

        if (forgotPasswordResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not send email. ${forgotPasswordResult.message ? `Cause: "${forgotPasswordResult.message}"` : ''}`,
            });
            return;
        }

        this.modalService.openMessageBox({
            type: MessageBoxType.Success,
            title: 'Success',
            message: `Email message was send`,
        });

        await this.router.navigate(['/log-in']);
    }
}
