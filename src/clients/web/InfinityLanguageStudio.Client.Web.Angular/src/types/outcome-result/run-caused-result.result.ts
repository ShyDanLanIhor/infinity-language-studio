import { OutresStatus } from './outres-status.enum';
import { RunResult } from './run-result.result';

export class RunCausedResult<TCause extends string | number, TValue>
    extends RunResult<TValue>
    implements RunCausedResult<TCause, TValue>
{
    public cause: TCause;

    constructor(
        status: OutresStatus,
        message: string,
        value: TValue,
        cause: TCause,
    ) {
        super(status, message, value);
        this.cause = cause;
    }
}
