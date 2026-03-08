export class PredicateRequest<TEntity> {
    public predicate: (entity: TEntity) => boolean;

    constructor(predicate: (entity: TEntity) => boolean) {
        this.predicate = predicate;
    }
}
