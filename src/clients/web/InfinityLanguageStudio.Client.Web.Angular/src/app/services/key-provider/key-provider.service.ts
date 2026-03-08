import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { RunResult } from '../../../types/outcome-result/run-result.result';
import { API_SERVICE_ENDPOINT_PREFIX } from '../service.constant';
import { firstValueFrom } from 'rxjs';
import { IRunResult } from '../../../types/outcome-result/run-result.interface';
import { OutresStatus } from '../../../types/outcome-result/outres-status.enum';

@Injectable({
    providedIn: 'root',
})
export class KeyProviderService {
    private controllerEndpointPrefixInternal = 'key-provider';

    protected get controllerEndpointPrefix(): string {
        return this.controllerEndpointPrefixInternal;
    }

    protected constructor(protected httpClient: HttpClient) {}

    public async getGoogleMapsApiKey(): Promise<RunResult<string>> {
        let result: RunResult<string>;

        try {
            const url = `${API_SERVICE_ENDPOINT_PREFIX}/${this.controllerEndpointPrefix}/get-google-maps-api-key`;
            const data = await firstValueFrom(
                this.httpClient.get<IRunResult<string>>(url),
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
}
