import { IRunCausedOutcome } from './run-caused-outcome.interface';
import { IRunResult } from './run-result.interface';

interface IRunCausedResult<TCause extends string | number, TValue>
    extends IRunResult<TValue>, IRunCausedOutcome<TCause> {}
