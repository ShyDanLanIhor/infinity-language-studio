export class IdRequest<TId = string> {
    public id: TId;

    constructor(id: TId) {
        this.id = id;
    }
}
