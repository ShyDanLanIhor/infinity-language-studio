import { OutresStatus } from './outres-status.enum';
import { IRunCausedOutcome } from './run-caused-outcome.interface';
import { RunOutcome } from './run-outcome.result';

export class RunCausedOutcome<TCause extends string | number>
    extends RunOutcome
    implements IRunCausedOutcome<TCause>
{
    public cause: TCause;

    constructor(status: OutresStatus, message: string, cause: TCause) {
        super(status, message);
        this.cause = cause;
    }
}
