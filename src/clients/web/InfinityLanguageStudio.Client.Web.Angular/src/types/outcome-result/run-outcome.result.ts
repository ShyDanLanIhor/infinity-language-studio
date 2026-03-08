import { OutresStatus } from './outres-status.enum';
import { IRunOutcome } from './run-outcome.interface';

export class RunOutcome implements IRunOutcome {
    constructor(
        public state: OutresStatus,
        public message: string,
    ) {}

    public get isSuccessed(): boolean {
        return this.state === OutresStatus.Success;
    }

    public get isFailed(): boolean {
        return this.state === OutresStatus.Failure;
    }
}
