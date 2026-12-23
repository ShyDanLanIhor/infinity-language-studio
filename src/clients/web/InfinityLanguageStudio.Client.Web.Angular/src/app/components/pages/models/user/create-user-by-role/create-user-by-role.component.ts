import { Component } from '@angular/core';
import {
    FormControl,
    FormGroup,
    ReactiveFormsModule,
    Validators,
} from '@angular/forms';
import { UnderlinedTextInputComponent } from '../../../../shared/input/underlined/underlined-text-input/underlined-text-input.component';
import { UnderlinedPasswordInputComponent } from '../../../../shared/input/underlined/underlined-password-input/underlined-password-input.component';
import { UnderlinedEmailInputComponent } from '../../../../shared/input/underlined/underlined-email-input/underlined-email-input.component';
import {
    FuturisticAlertComponent,
    FuturisticAlertType,
} from '../../../../shared/alert/futuristic-alert/futuristic-alert.component';
import { NON_ALPHANUMERIC } from '../../../../components.constants';
import { AccountService } from '../../../../../services/account/account.service';
import { ValidatorsService } from '../../../../../services/validators/validators.service';
import { ModalService } from '../../../../../services/modal/modal.service';
import { ActivatedRoute, Router } from '@angular/router';
import { CreateUserByRoleModel } from '../../../../../../types/models/auth/create-user-by-role.model';
import { DataRequest } from '../../../../../../types/requests/basic/data.request';
import { MessageBoxType } from '../../../../../services/modal/components/message-box/message-box.component';

@Component({
    selector: 'app-create-user-by-role',
    imports: [
        ReactiveFormsModule,
        UnderlinedTextInputComponent,
        UnderlinedPasswordInputComponent,
        UnderlinedEmailInputComponent,
        FuturisticAlertComponent,
    ],
    templateUrl: './create-user-by-role.component.html',
    styleUrl: './create-user-by-role.component.css',
})
export class CreateUserByRoleComponent {
    AlertType = FuturisticAlertType;

    roleName: string = null!;

    createUserForm = new FormGroup(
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
        },
        {
            validators: this.validators
                .controlsMatch('password', 'confirmPassword')
                .withName('passwordConfirmed'),
        },
    );

    constructor(
        private accountService: AccountService,
        private validators: ValidatorsService,
        private modalService: ModalService,
        private route: ActivatedRoute,
        private router: Router,
    ) {}

    ngOnInit(): void {
        this.route.queryParams.subscribe((params) => {
            this.roleName = params['role'];

            if (!this.roleName) {
                this.router.navigate(['/not-found']);
            }
        });
    }

    async registerUser() {
        const createUserModel = new CreateUserByRoleModel(
            this.createUserForm.value.username!,
            this.createUserForm.value.email!,
            this.createUserForm.value.password!,
            this.roleName,
        );

        const createUserRequest = new DataRequest<CreateUserByRoleModel>(
            createUserModel,
        );

        const createUserResult =
            await this.accountService.createUserByRole(createUserRequest);

        if (createUserResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not register user. ${createUserResult.message ? `Cause: "${createUserResult.message}"` : ''}`,
            });
            return;
        }

        await this.router.navigate(['/user/users']);
    }
}
