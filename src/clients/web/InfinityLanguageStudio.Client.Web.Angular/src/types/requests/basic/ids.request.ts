export class IdsRequest<TId = string> {
    public ids: TId[];

    constructor(ids: TId[]) {
        this.ids = ids;
    }
}
