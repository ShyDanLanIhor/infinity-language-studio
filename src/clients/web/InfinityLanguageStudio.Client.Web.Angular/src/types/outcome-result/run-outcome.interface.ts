import { OutresStatus } from './outres-status.enum';

export interface IRunOutcome {
    state: OutresStatus;
    message: string;
}
