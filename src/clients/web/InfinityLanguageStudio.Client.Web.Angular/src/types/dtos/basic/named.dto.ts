import { DtoBase } from './base.dto';

export interface NamedDto<TId = string> extends DtoBase<TId>, INamed {
    name: string;
}
