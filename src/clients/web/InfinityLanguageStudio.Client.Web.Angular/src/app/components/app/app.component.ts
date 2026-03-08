import { ChangeDetectorRef, Component, Injectable } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { SharedDivIconDropdownComponent } from '../shared/div/shared-div-icon-dropdown/shared-div-icon-dropdown.component';
import {
    AuthService,
    CurrentUserModel,
} from '../../services/auth/auth.service';
import { AccountService } from '../../services/account/account.service';
import { ModalService } from '../../services/modal/modal.service';
import { MessageBoxType } from '../../services/modal/components/message-box/message-box.component';
import { KeyProviderService } from '../../services/key-provider/key-provider.service';
import { GoogleMapsService } from '../../services/google/maps/google-maps.service';

@Injectable()
@Component({
    selector: 'app-root',
    standalone: true,
    imports: [
        CommonModule,
        RouterOutlet,
        RouterLink,
        SharedDivIconDropdownComponent,
    ],
    templateUrl: './app.component.html',
    styleUrl: './app.component.css',
})
export class AppComponent {
    private userSubscription: any;
    currentUser: CurrentUserModel | null = null;

    constructor(
        private accountService: AccountService,
        private authService: AuthService,
        private modalService: ModalService,
        private router: Router,
        private cdr: ChangeDetectorRef,
        private googleMapsService: GoogleMapsService,
        private keyProviderService: KeyProviderService,
    ) {}

    async signOut() {
        var signOutResult = await this.accountService.signOut();

        if (signOutResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not sign out. ${signOutResult.message ? `Cause: "${signOutResult.message}"` : ''}`,
            });
            return;
        }

        this.authService.removeToken();

        await this.router.navigate(['/']);
    }

    async ngOnInit() {
        this.currentUser = this.authService.currentUser;

        this.userSubscription = this.authService.userChanged.subscribe(
            (user: CurrentUserModel | null) => {
                this.currentUser = user;
                this.cdr.detectChanges();
            },
        );

        const googleMapsApiKeyResult =
            await this.keyProviderService.getGoogleMapsApiKey();

        if (googleMapsApiKeyResult.isSuccessed) {
            const googleMapsApiKey = googleMapsApiKeyResult.value;

            if (googleMapsApiKey) {
                this.googleMapsService
                    .loadGoogleMaps(googleMapsApiKey)
                    .then(() => console.log('Google Maps ready'))
                    .catch((error) =>
                        console.error('Error loading Google Maps:', error),
                    );
            }
        } else {
            console.log(googleMapsApiKeyResult.message);
        }
    }

    loadScript(name: string): Promise<void> {
        return new Promise<void>((resolve, reject) => {
            let script = document.createElement('script');
            script.type = 'text/javascript';
            script.src = name;
            script.onload = () => {
                console.log('Google maps script loaded');
                resolve();
            };
            script.onerror = (error) => reject(error);
            document.getElementsByTagName('head')[0].appendChild(script);
        });
    }

    ngOnDestroy(): void {
        if (this.userSubscription) {
            this.userSubscription.unsubscribe();
        }
    }
}
