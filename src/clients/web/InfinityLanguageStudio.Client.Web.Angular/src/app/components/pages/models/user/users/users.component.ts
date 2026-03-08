import { Component } from '@angular/core';
import { AppUserModel } from '../../../../../../types/models/app-user.model';
import {
    AuthService,
    CurrentUserModel,
} from '../../../../../services/auth/auth.service';
import { AppUserService } from '../../../../../services/models/app-user/app-user.service';
import { ModalService } from '../../../../../services/modal/modal.service';
import { Router } from '@angular/router';
import { MessageBoxType } from '../../../../../services/modal/components/message-box/message-box.component';
import { IdRequest } from '../../../../../../types/requests/basic/id.request';
import { ROLE_TEACHER } from '../../../../../../types/models/app-role.model';
import { AccountService } from '../../../../../services/account/account.service';

@Component({
    selector: 'app-users',
    imports: [],
    templateUrl: './users.component.html',
    styleUrl: './users.component.css',
})
export class UsersComponent {
    users: AppUserModel[] = [];
    currentUser: CurrentUserModel = null!;

    constructor(
        private authService: AuthService,
        private accountService: AccountService,
        private appUserService: AppUserService,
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

        this.currentUser = currentUser;

        var usersResult = await this.appUserService.retrieveAll();

        if (usersResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not get users. ${usersResult.message ? `Cause: "${usersResult.message}"` : ''}`,
            });
            await this.router.navigate(['/not-found']);
            return;
        }

        this.users = usersResult.value!;
    }

    async createTeacher() {
        await this.router.navigate(['/user/create-user-by-role'], {
            queryParams: { role: ROLE_TEACHER },
        });
    }

    async deleteUser(userId: string) {
        const deleteUserIdRequest = new IdRequest(userId);

        var deleteUserResult =
            await this.accountService.deleteUser(deleteUserIdRequest);

        if (deleteUserResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not delete user. ${deleteUserResult.message ? `Cause: "${deleteUserResult.message}"` : ''}`,
            });
            return;
        }

        this.users = [...this.users.filter((user) => user.id !== userId)];

        this.modalService.openMessageBox({
            type: MessageBoxType.Success,
            title: 'Success',
            message: `User was deleted`,
        });
    }
}
