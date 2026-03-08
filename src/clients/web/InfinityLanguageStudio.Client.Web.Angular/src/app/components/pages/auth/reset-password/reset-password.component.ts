import { Component } from '@angular/core';
import {
    FormControl,
    FormGroup,
    ReactiveFormsModule,
    Validators,
} from '@angular/forms';
import { UnderlinedPasswordInputComponent } from '../../../shared/input/underlined/underlined-password-input/underlined-password-input.component';
import {
    FuturisticAlertComponent,
    FuturisticAlertType,
} from '../../../shared/alert/futuristic-alert/futuristic-alert.component';
import { NON_ALPHANUMERIC } from '../../../components.constants';
import { AccountService } from '../../../../services/account/account.service';
import { ValidatorsService } from '../../../../services/validators/validators.service';
import { ModalService } from '../../../../services/modal/modal.service';
import { ActivatedRoute, Router } from '@angular/router';
import { ResetPasswordModel } from '../../../../../types/models/auth/reset-password.model';
import { DataRequest } from '../../../../../types/requests/basic/data.request';
import { MessageBoxType } from '../../../../services/modal/components/message-box/message-box.component';

@Component({
    selector: 'app-reset-password',
    standalone: true,
    imports: [
        ReactiveFormsModule,
        UnderlinedPasswordInputComponent,
        FuturisticAlertComponent,
    ],
    templateUrl: './reset-password.component.html',
    styleUrl: './reset-password.component.css',
})
export class ResetPasswordComponent {
    AlertType = FuturisticAlertType;

    resetPasswordForm = new FormGroup(
        {
            password: new FormControl(
                '',
                Validators.compose([
                    Validators.required,
                    Validators.minLength(8),
                    Validators.pattern(`[a-zA-Z0-9${NON_ALPHANUMERIC}]+`),
                    this.validators
                        .matchRegex(/[a-zа-я]/)
                        .withName('hasLowerLetter'),
                    this.validators
                        .matchRegex(/[A-ZА-Я]/)
                        .withName('hasUpperLetter'),
                    this.validators.matchRegex(/[0-9]/).withName('hasNumber'),
                    this.validators
                        .matchRegex(`[${NON_ALPHANUMERIC}]`)
                        .withName('hasNonAlphanumericCharacter'),
                ]),
            ),
            confirmPassword: new FormControl(
                '',
                Validators.compose([Validators.required]),
            ),
        },
        {
            validators: this.validators
                .controlsMatch('password', 'confirmPassword')
                .withName('passwordConfirmed'),
        },
    );

    userId: string = null!;
    token: string = null!;

    constructor(
        private accountService: AccountService,
        private validators: ValidatorsService,
        private modalService: ModalService,
        private router: Router,
        private route: ActivatedRoute,
    ) {}

    ngOnInit(): void {
        this.route.queryParams.subscribe((params) => {
            const userId = params['userId'];
            if (!userId) {
                this.router.navigate(['/not-found']);
            }

            const token = params['token'];
            if (!token) {
                this.router.navigate(['/not-found']);
            }

            this.userId = userId;
            this.token = token;
        });
    }

    async resetPassword() {
        const resetPasswordModel: ResetPasswordModel = new ResetPasswordModel(
            this.userId,
            this.token,
            this.resetPasswordForm.value.password!,
        );

        const resetPasswordRequest: DataRequest<ResetPasswordModel> =
            new DataRequest<ResetPasswordModel>(resetPasswordModel);

        const resetPasswordResult =
            await this.accountService.resetPassword(resetPasswordRequest);

        if (resetPasswordResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not reset password. ${resetPasswordResult.message ? `Cause: "${resetPasswordResult.message}"` : ''}`,
            });
            return;
        }

        this.modalService.openMessageBox({
            type: MessageBoxType.Success,
            title: 'Success',
            message: `Password is reset`,
        });

        await this.router.navigate(['/log-in']);
    }
}
