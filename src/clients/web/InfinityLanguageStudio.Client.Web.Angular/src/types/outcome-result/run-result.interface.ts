import { IRunOutcome } from './run-outcome.interface';

export interface IRunResult<TValue> extends IRunOutcome {
    value: TValue | null;
}
