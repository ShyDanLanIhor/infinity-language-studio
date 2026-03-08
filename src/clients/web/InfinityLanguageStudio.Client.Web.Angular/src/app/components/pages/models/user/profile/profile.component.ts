import { ChangeDetectorRef, Component } from '@angular/core';
import { UnderlinedTextInputComponent } from '../../../../shared/input/underlined/underlined-text-input/underlined-text-input.component';
import {
    AuthService,
    CurrentUserModel,
} from '../../../../../services/auth/auth.service';
import { AccountService } from '../../../../../services/account/account.service';
import { AppUserService } from '../../../../../services/models/app-user/app-user.service';
import { IdRequest } from '../../../../../../types/requests/basic/id.request';
import { Router } from '@angular/router';
import { SendEmailConfirmationModel } from '../../../../../../types/models/auth/send-email-confirmation.model';
import { ModalService } from '../../../../../services/modal/modal.service';
import { DataRequest } from '../../../../../../types/requests/basic/data.request';
import { CommonModule } from '@angular/common';
import { AppUserModel } from '../../../../../../types/models/app-user.model';
import { MessageBoxType } from '../../../../../services/modal/components/message-box/message-box.component';

@Component({
    selector: 'app-profile',
    imports: [UnderlinedTextInputComponent, CommonModule],
    templateUrl: './profile.component.html',
    styleUrl: './profile.component.css',
})
export class ProfileComponent {
    private userSubscription: any;
    public currentUser: CurrentUserModel | null = null;
    public currentAppUser: AppUserModel | null = null;

    constructor(
        private authService: AuthService,
        private accountService: AccountService,
        private appUserService: AppUserService,
        private modalService: ModalService,
        private router: Router,
        private cdr: ChangeDetectorRef,
    ) {}

    async ngOnInit() {
        await this.updateCurrentUser();

        this.userSubscription = this.authService.userChanged.subscribe(
            (user: CurrentUserModel | null) => {
                this.updateCurrentUser();
            },
        );
    }

    ngOnDestroy(): void {
        if (this.userSubscription) {
            this.userSubscription.unsubscribe();
        }
    }

    async sendEmailConfirmation() {
        const sendEmailConfirmationModel = new SendEmailConfirmationModel(
            this.currentUser!.id,
        );

        const sendEmailConfirmationRequest = new DataRequest(
            sendEmailConfirmationModel,
        );

        var sendEmailConfirmationResult =
            await this.accountService.sendEmailConfirmation(
                sendEmailConfirmationRequest,
            );

        if (sendEmailConfirmationResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could send email confirmation. ${sendEmailConfirmationResult.message ? `Cause: "${sendEmailConfirmationResult.message}"` : ''}`,
            });
            return;
        }

        this.modalService.openMessageBox({
            type: MessageBoxType.Success,
            title: 'Success',
            message: `Email confirmation sent`,
        });
    }

    async updateCurrentUser() {
        this.currentUser = this.authService.currentUser;

        if (!this.currentUser) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Info,
                title: 'Information',
                message: `Session ended`,
            });
            await this.router.navigate(['/']);
            return;
        }

        const currentAppUserIdRequest = new IdRequest(this.currentUser.id);

        const currentAppUserResult = await this.appUserService.retrieveById(
            currentAppUserIdRequest,
        );

        if (currentAppUserResult.isSuccessed) {
            this.currentAppUser = currentAppUserResult.value;
        }

        this.cdr.detectChanges();
    }

    async createPerson() {
        await this.router.navigate(['/app-person/create-app-person']);
    }

    async editPerson() {
        await this.router.navigate(['/app-person/edit-app-person']);
    }

    async goToUserLessons() {
        await this.router.navigate(['/lesson/user-lessons']);
    }

    async goToUsers() {
        await this.router.navigate(['/user/users']);
    }
}
