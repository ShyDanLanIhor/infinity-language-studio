import { IIdentifiable } from '../../interfaces/basic/identifiable.interface';

export class EntityRequest<TEntity extends IIdentifiable = IIdentifiable> {
    public entity: TEntity;

    constructor(entity: TEntity) {
        this.entity = entity;
    }
}
