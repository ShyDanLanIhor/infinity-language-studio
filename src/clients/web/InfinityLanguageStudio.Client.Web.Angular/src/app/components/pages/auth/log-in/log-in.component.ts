import { Component } from '@angular/core';
import {
    FormControl,
    FormGroup,
    ReactiveFormsModule,
    Validators,
} from '@angular/forms';
import { UnderlinedTextInputComponent } from '../../../shared/input/underlined/underlined-text-input/underlined-text-input.component';
import { UnderlinedPasswordInputComponent } from '../../../shared/input/underlined/underlined-password-input/underlined-password-input.component';
import {
    FuturisticAlertComponent,
    FuturisticAlertType,
} from '../../../shared/alert/futuristic-alert/futuristic-alert.component';
import { Router, RouterLink } from '@angular/router';
import { ValidatorsService } from '../../../../services/validators/validators.service';
import { NON_ALPHANUMERIC } from '../../../components.constants';
import { DataRequest } from '../../../../../types/requests/basic/data.request';
import { SignInModel } from '../../../../../types/models/auth/sign-in.model';
import { AccountService } from '../../../../services/account/account.service';
import { AuthService } from '../../../../services/auth/auth.service';
import { ModalService } from '../../../../services/modal/modal.service';
import { MessageBoxType } from '../../../../services/modal/components/message-box/message-box.component';

@Component({
    selector: 'app-log-in',
    standalone: true,
    imports: [
        ReactiveFormsModule,
        RouterLink,
        UnderlinedTextInputComponent,
        UnderlinedPasswordInputComponent,
        FuturisticAlertComponent,
    ],
    templateUrl: './log-in.component.html',
    styleUrl: './log-in.component.css',
})
export class LogInComponent {
    AlertType = FuturisticAlertType;

    logInForm = new FormGroup({
        username: new FormControl(
            '',
            Validators.compose([
                Validators.required,
                Validators.minLength(4),
                Validators.pattern('[a-zA-Z0-9]+'),
            ]),
        ),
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
    });

    constructor(
        private accountService: AccountService,
        private authService: AuthService,
        private validators: ValidatorsService,
        private modalService: ModalService,
        private router: Router,
    ) {}

    async logInUser() {
        const signInModel: SignInModel = new SignInModel(
            this.logInForm.value.username!,
            this.logInForm.value.password!,
        );

        const signInRequest: DataRequest<SignInModel> =
            new DataRequest<SignInModel>(signInModel);

        const signInResult = await this.accountService.signIn(signInRequest);

        if (signInResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not log in. ${signInResult.message ? `Cause: "${signInResult.message}"` : ''}`,
            });
            return;
        }

        const token = signInResult.value;
        this.authService.setToken(token!);

        await this.router.navigate(['/profile']);
    }
}
