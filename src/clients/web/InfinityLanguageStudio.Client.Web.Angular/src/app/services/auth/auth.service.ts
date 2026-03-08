import { EventEmitter, Injectable } from '@angular/core';
import { RunResult } from '../../../types/outcome-result/run-result.result';
import { jwtDecode } from 'jwt-decode';
import {
    CLAIM_EMAIL,
    CLAIM_ID,
    CLAIM_ROLE,
    CLAIM_USERNAME,
} from '../service.constant';
import { OutresStatus } from '../../../types/outcome-result/outres-status.enum';
import {
    ROLE_ADMINISTRATOR,
    ROLE_STUDENT,
    ROLE_TEACHER,
} from '../../../types/models/app-role.model';

export class CurrentUserModel {
    constructor(
        public id: string,
        public userName?: string,
        public email?: string,
        public roles: string[] = [],
    ) {}

    public get isAdministrator(): boolean {
        return this.roles.includes(ROLE_ADMINISTRATOR);
    }

    public get isTeacher(): boolean {
        return this.roles.includes(ROLE_TEACHER);
    }

    public get isStudent(): boolean {
        return this.roles.includes(ROLE_STUDENT);
    }
}

@Injectable({
    providedIn: 'root',
})
export class AuthService {
    private readonly tokenKey = 'app_user_token';
    public userChanged: EventEmitter<CurrentUserModel | null> =
        new EventEmitter<CurrentUserModel | null>();

    constructor() {}

    public get currentUser(): CurrentUserModel | null {
        const token = this.getToken();
        return token ? this.decodeToken(token) : null;
    }

    public get isAuthenticated(): boolean {
        return !!this.getToken();
    }

    public setToken(token: string): void {
        localStorage.setItem(this.tokenKey, token);
        const user = this.decodeToken(token);
        this.userChanged.emit(user);
    }

    public getToken(): string | null {
        const token: string | null = localStorage.getItem(this.tokenKey);

        if (!token) {
            return null;
        }

        const payload: any = jwtDecode(token);

        const exp = payload.exp;
        if (exp && Date.now() >= exp * 1000) {
            this.removeToken();
            return null;
        }

        return token;
    }

    public removeToken(): void {
        localStorage.removeItem(this.tokenKey);
        this.userChanged.emit(null);
    }

    private decodeToken(token: string): CurrentUserModel | null {
        try {
            const payload: any = jwtDecode(token);

            const id = payload[CLAIM_ID];
            const userName = payload[CLAIM_USERNAME] || null;
            const email = payload[CLAIM_EMAIL] || null;

            let roles: string[] = [];
            if (Array.isArray(payload[CLAIM_ROLE])) {
                roles = payload[CLAIM_ROLE];
            } else if (payload[CLAIM_ROLE]) {
                roles = [payload[CLAIM_ROLE]];
            }

            return new CurrentUserModel(id, userName, email, roles);
        } catch (e) {
            console.error('Token decoding failed. Returning null.', e);
            return null;
        }
    }

    public async loadCurrentUser(
        accountService: any,
    ): Promise<RunResult<CurrentUserModel>> {
        const tokenResult = await accountService.getCurrentAppUserToken();

        if (tokenResult.isFailed) {
            return new RunResult<CurrentUserModel>(
                tokenResult.state,
                tokenResult.message,
            );
        }

        const user = this.decodeToken(tokenResult.value);

        if (user) {
            this.setToken(tokenResult.value);
            return new RunResult<CurrentUserModel>(
                tokenResult.state,
                tokenResult.message,
                user,
            );
        } else {
            return new RunResult<CurrentUserModel>(
                OutresStatus.Failure,
                'Could not get decoded token.',
            );
        }
    }
}
