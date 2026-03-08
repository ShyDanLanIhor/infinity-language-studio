import { IIdentifiable } from '../../interfaces/basic/identifiable.interface';

export interface DtoBase<TId = string> extends IIdentifiable<TId> {
    id: TId;
}
