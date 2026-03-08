import { DtoBase } from '../../dtos/basic/base.dto';

export class ModelBase<TId = string> implements DtoBase<TId> {
    public id!: TId;

    public static fromDto(dto: DtoBase): ModelBase {
        const model = new ModelBase();
        model.id = dto.id;

        return model;
    }
}
