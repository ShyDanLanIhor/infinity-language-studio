import { OutresStatus } from './outres-status.enum';
import { RunOutcome } from './run-outcome.result';
import { IRunResult } from './run-result.interface';

export class RunResult<TValue>
    extends RunOutcome
    implements IRunResult<TValue>
{
    public value: TValue | null;

    constructor(
        state: OutresStatus,
        message: string,
        value: TValue | null = null,
    ) {
        super(state, message);
        this.value = value;
    }

    public static fromValue<TValue>(
        value: TValue | null,
        message: string = '',
    ): RunResult<TValue> {
        return new RunResult(OutresStatus.Success, message, value);
    }

    public static toValue<TValue>(result: RunResult<TValue>): TValue | null {
        return result.value;
    }
}
