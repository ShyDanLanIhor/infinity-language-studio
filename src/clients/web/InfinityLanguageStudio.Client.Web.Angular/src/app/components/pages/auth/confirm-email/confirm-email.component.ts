import { ChangeDetectorRef, Component, resource } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { ConfirmEmailModel } from '../../../../../types/models/auth/confirm-email.model';
import { AccountService } from '../../../../services/account/account.service';
import { DataRequest } from '../../../../../types/requests/basic/data.request';
import {
    FuturisticAlertComponent,
    FuturisticAlertType,
} from '../../../shared/alert/futuristic-alert/futuristic-alert.component';

@Component({
    selector: 'app-confirm-email',
    imports: [FuturisticAlertComponent],
    templateUrl: './confirm-email.component.html',
    styleUrl: './confirm-email.component.css',
})
export class ConfirmEmailComponent {
    AlertType = FuturisticAlertType;

    email: string | null = null;
    token: string | null = null;

    errorMessage: string | null = null;

    constructor(
        private route: ActivatedRoute,
        private router: Router,
        private accountService: AccountService,
        private cdr: ChangeDetectorRef,
    ) {
        this.route.queryParams.subscribe((params) => {
            this.email = params['email'];
            this.token = params['token'];
        });
    }

    async ngOnInit() {
        if (!this.email || !this.token) {
            this.router.navigate(['/not-found']);
        }

        var data: ConfirmEmailModel = new ConfirmEmailModel(
            this.email!,
            this.token!,
        );

        var request: DataRequest<ConfirmEmailModel> =
            new DataRequest<ConfirmEmailModel>(data);

        var confirmResult = await this.accountService.confirmEmail(request);

        if (confirmResult.isFailed) {
            this.errorMessage = confirmResult.message;
            return;
        }
    }
}
