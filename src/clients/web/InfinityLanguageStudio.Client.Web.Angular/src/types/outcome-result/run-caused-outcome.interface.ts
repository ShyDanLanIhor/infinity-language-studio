import { IRunOutcome } from './run-outcome.interface';

export interface IRunCausedOutcome<
    TCause extends string | number,
> extends IRunOutcome {
    cause: TCause;
}
