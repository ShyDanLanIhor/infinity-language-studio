import { Component } from '@angular/core';
import {
    FormControl,
    FormGroup,
    ReactiveFormsModule,
    Validators,
} from '@angular/forms';
import { UnderlinedTextInputComponent } from '../../../shared/input/underlined/underlined-text-input/underlined-text-input.component';
import { UnderlinedPasswordInputComponent } from '../../../shared/input/underlined/underlined-password-input/underlined-password-input.component';
import { UnderlinedEmailInputComponent } from '../../../shared/input/underlined/underlined-email-input/underlined-email-input.component';
import {
    FuturisticAlertComponent,
    FuturisticAlertType,
} from '../../../shared/alert/futuristic-alert/futuristic-alert.component';
import { ActivatedRoute, Router } from '@angular/router';
import { ValidatorsService } from '../../../../services/validators/validators.service';
import { NON_ALPHANUMERIC } from '../../../components.constants';
import { DataRequest } from '../../../../../types/requests/basic/data.request';
import { SignUpModel } from '../../../../../types/models/auth/sign-up.model';
import { AccountService } from '../../../../services/account/account.service';
import { SignInModel } from '../../../../../types/models/auth/sign-in.model';
import { AuthService } from '../../../../services/auth/auth.service';
import { ModalService } from '../../../../services/modal/modal.service';
import { MessageBoxType } from '../../../../services/modal/components/message-box/message-box.component';

@Component({
    selector: 'app-register',
    standalone: true,
    imports: [
        ReactiveFormsModule,
        UnderlinedTextInputComponent,
        UnderlinedPasswordInputComponent,
        UnderlinedEmailInputComponent,
        FuturisticAlertComponent,
    ],
    templateUrl: './register.component.html',
    styleUrl: './register.component.css',
})
export class RegisterComponent {
    AlertType = FuturisticAlertType;

    registerForm = new FormGroup(
        {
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
            confirmPassword: new FormControl(
                '',
                Validators.compose([Validators.required]),
            ),
            email: new FormControl('', [Validators.required, Validators.email]),
            role: new FormControl('', Validators.required),
        },
        {
            validators: this.validators
                .controlsMatch('password', 'confirmPassword')
                .withName('passwordConfirmed'),
        },
    );

    constructor(
        private accountService: AccountService,
        private authService: AuthService,
        private validators: ValidatorsService,
        private modalService: ModalService,
        private router: Router,
        private route: ActivatedRoute,
    ) {}

    ngOnInit(): void {
        this.route.queryParams.subscribe((params) => {
            const role = params['role'];
            if (!role) {
                this.router.navigate(['/not-found']);
            }
            this.registerForm.get('role')?.setValue(role);
        });
    }

    async registerUser() {
        const signUpModel: SignUpModel = new SignUpModel(
            this.registerForm.value.username!,
            this.registerForm.value.email!,
            this.registerForm.value.password!,
            this.registerForm.value.role!,
        );

        const signUpRequest: DataRequest<SignUpModel> =
            new DataRequest<SignUpModel>(signUpModel);

        const signUpResult = await this.accountService.signUp(signUpRequest);

        if (signUpResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not register user. ${signUpResult.message ? `Cause: "${signUpResult.message}"` : ''}`,
            });
            return;
        }

        const signInModel: SignInModel = new SignInModel(
            this.registerForm.value.username!,
            this.registerForm.value.password!,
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
