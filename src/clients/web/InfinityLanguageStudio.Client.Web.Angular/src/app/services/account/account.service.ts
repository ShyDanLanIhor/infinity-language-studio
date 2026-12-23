import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { RunOutcome } from '../../../types/outcome-result/run-outcome.result';
import { DataRequest } from '../../../types/requests/basic/data.request';
import { ForgotPasswordModel } from '../../../types/models/auth/forgot-password.model';
import { API_SERVICE_ENDPOINT_PREFIX } from '../service.constant';
import { firstValueFrom } from 'rxjs';
import { IRunOutcome } from '../../../types/outcome-result/run-outcome.interface';
import { OutresStatus } from '../../../types/outcome-result/outres-status.enum';
import { ResetPasswordModel } from '../../../types/models/auth/reset-password.model';
import { ConfirmEmailModel } from '../../../types/models/auth/confirm-email.model';
import { SignUpModel } from '../../../types/models/auth/sign-up.model';
import { CreateUserByRoleModel } from '../../../types/models/auth/create-user-by-role.model';
import { SignInModel } from '../../../types/models/auth/sign-in.model';
import { RunResult } from '../../../types/outcome-result/run-result.result';
import { AppUserModel } from '../../../types/models/app-user.model';
import { IRunResult } from '../../../types/outcome-result/run-result.interface';
import { AppUserDto } from '../../../types/dtos/app-user.dto';
import { SendEmailConfirmationModel } from '../../../types/models/auth/send-email-confirmation.model';
import { IdRequest } from '../../../types/requests/basic/id.request';

@Injectable({
    providedIn: 'root',
})
export class AccountService {
    private controllerEndpointPrefixInternal = 'account';

    protected get controllerEndpointPrefix(): string {
        return this.controllerEndpointPrefixInternal;
    }

    protected constructor(protected httpClient: HttpClient) {}

    public async forgotPassword(
        request: DataRequest<ForgotPasswordModel>,
    ): Promise<RunOutcome> {
        let result: RunOutcome;

        try {
            const url = `${API_SERVICE_ENDPOINT_PREFIX}/${this.controllerEndpointPrefix}/forgot-password`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunOutcome>(url, request),
            );
            result = new RunOutcome(data.state, data.message);
        } catch (err: any) {
            console.error('Error fetching data', err);

            if ('error' in err) {
                const error = err.error;

                if ('state' in error && 'message' in error) {
                    result = new RunOutcome(error.state, error.message);
                }
            } else {
                result = new RunOutcome(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }

        return result!;
    }

    public async resetPassword(
        request: DataRequest<ResetPasswordModel>,
    ): Promise<RunOutcome> {
        let result: RunOutcome;

        try {
            const url = `${API_SERVICE_ENDPOINT_PREFIX}/${this.controllerEndpointPrefix}/reset-password`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunOutcome>(url, request),
            );
            result = new RunOutcome(data.state, data.message);
        } catch (err: any) {
            console.error('Error fetching data', err);

            if ('error' in err) {
                const error = err.error;

                if ('state' in error && 'message' in error) {
                    result = new RunOutcome(error.state, error.message);
                }
            } else {
                result = new RunOutcome(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }

        return result!;
    }

    public async confirmEmail(
        request: DataRequest<ConfirmEmailModel>,
    ): Promise<RunOutcome> {
        let result: RunOutcome;

        try {
            const url = `${API_SERVICE_ENDPOINT_PREFIX}/${this.controllerEndpointPrefix}/confirm-email`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunOutcome>(url, request),
            );
            result = new RunOutcome(data.state, data.message);
        } catch (err: any) {
            console.error('Error fetching data', err);

            if ('error' in err) {
                const error = err.error;

                if ('state' in error && 'message' in error) {
                    result = new RunOutcome(error.state, error.message);
                }
            } else {
                result = new RunOutcome(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }

        return result!;
    }

    public async sendEmailConfirmation(
        request: DataRequest<SendEmailConfirmationModel>,
    ): Promise<RunOutcome> {
        let result: RunOutcome;

        try {
            const url = `${API_SERVICE_ENDPOINT_PREFIX}/${this.controllerEndpointPrefix}/send-email-confirmation`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunOutcome>(url, request),
            );
            result = new RunOutcome(data.state, data.message);
        } catch (err: any) {
            console.error('Error fetching data', err);

            if ('error' in err) {
                const error = err.error;

                if ('state' in error && 'message' in error) {
                    result = new RunOutcome(error.state, error.message);
                }
            } else {
                result = new RunOutcome(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }

        return result!;
    }

    public async signUp(
        request: DataRequest<SignUpModel>,
    ): Promise<RunOutcome> {
        let result: RunOutcome;

        try {
            const url = `${API_SERVICE_ENDPOINT_PREFIX}/${this.controllerEndpointPrefix}/sign-up`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunOutcome>(url, request),
            );
            result = new RunOutcome(data.state, data.message);
        } catch (err: any) {
            console.error('Error fetching data', err);

            if ('error' in err) {
                const error = err.error;

                if ('state' in error && 'message' in error) {
                    result = new RunOutcome(error.state, error.message);
                }
            } else {
                result = new RunOutcome(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }

        return result!;
    }

    public async createUserByRole(
        request: DataRequest<CreateUserByRoleModel>,
    ): Promise<RunOutcome> {
        let result: RunOutcome;

        try {
            const url = `${API_SERVICE_ENDPOINT_PREFIX}/${this.controllerEndpointPrefix}/create-user-by-role`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunOutcome>(url, request),
            );
            result = new RunOutcome(data.state, data.message);
        } catch (err: any) {
            console.error('Error fetching data', err);

            // The server answers without a body when the administrator is no longer signed in.
            result = new RunOutcome(
                err.error?.state ?? OutresStatus.Failure,
                err.error?.message ?? 'Error fetching data',
            );
        }

        return result;
    }

    public async signIn(
        request: DataRequest<SignInModel>,
    ): Promise<RunResult<string>> {
        let result: RunResult<string>;

        try {
            const url = `${API_SERVICE_ENDPOINT_PREFIX}/${this.controllerEndpointPrefix}/sign-in`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunResult<string>>(url, request),
            );
            result = new RunResult<string>(
                data.state,
                data.message,
                data.value,
            );
        } catch (err: any) {
            console.error('Error fetching data', err);

            if ('error' in err) {
                const error = err.error;

                if ('state' in error && 'message' in error) {
                    result = new RunResult<string>(error.state, error.message);
                }
            } else {
                result = new RunResult<string>(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }

        return result!;
    }

    public async signOut(): Promise<RunOutcome> {
        let result: RunOutcome;

        try {
            const url = `${API_SERVICE_ENDPOINT_PREFIX}/${this.controllerEndpointPrefix}/sign-out`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunOutcome>(url, null),
            );
            result = new RunOutcome(data.state, data.message);
        } catch (err: any) {
            console.error('Error fetching data', err);

            if ('error' in err) {
                const error = err.error;

                if ('state' in error && 'message' in error) {
                    result = new RunOutcome(error.state, error.message);
                }
            } else {
                result = new RunOutcome(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }

        return result!;
    }

    public async getCurrentAppUser(): Promise<RunResult<AppUserModel>> {
        let result: RunResult<AppUserModel>;

        try {
            const url = `${API_SERVICE_ENDPOINT_PREFIX}/${this.controllerEndpointPrefix}/get-current-app-user`;
            const data = await firstValueFrom(
                this.httpClient.get<IRunResult<AppUserDto>>(url),
            );
            result = new RunResult(data.state, data.message);
            if (data.value !== null) {
                result.value = AppUserModel.fromDto(data.value);
            }
        } catch (err: any) {
            console.error('Error fetching data', err);

            if ('error' in err) {
                const error = err.error;

                if ('state' in error && 'message' in error) {
                    result = new RunResult<AppUserModel>(
                        error.state,
                        error.message,
                    );
                }
            } else {
                result = new RunResult<AppUserModel>(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }

        return result!;
    }

    public async getCurrentAppUserToken(): Promise<RunResult<string>> {
        let result: RunResult<string>;

        try {
            const url = `${API_SERVICE_ENDPOINT_PREFIX}/${this.controllerEndpointPrefix}/get-current-app-user-token`;
            const data = await firstValueFrom(
                this.httpClient.get<IRunResult<string>>(url),
            );
            result = new RunResult(data.state, data.message, data.value);
        } catch (err: any) {
            console.error('Error fetching data', err);

            if ('error' in err) {
                const error = err.error;

                if ('state' in error && 'message' in error) {
                    result = new RunResult<string>(error.state, error.message);
                }
            } else {
                result = new RunResult<string>(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }

        return result!;
    }

    public async deleteUser(request: IdRequest): Promise<RunOutcome> {
        let result: RunOutcome;

        try {
            const url = `${API_SERVICE_ENDPOINT_PREFIX}/${this.controllerEndpointPrefix}/delete-user`;
            const data = await firstValueFrom(
                this.httpClient.post<IRunOutcome>(url, request),
            );
            result = new RunOutcome(data.state, data.message);
        } catch (err: any) {
            console.error('Error fetching data', err);

            if ('error' in err) {
                const error = err.error;

                if ('state' in error && 'message' in error) {
                    result = new RunOutcome(error.state, error.message);
                }
            } else {
                result = new RunOutcome(
                    OutresStatus.Failure,
                    'Error fetching data',
                );
            }
        }

        return result!;
    }
}
