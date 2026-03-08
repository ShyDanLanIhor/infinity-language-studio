import { NamedDto } from '../../dtos/basic/named.dto';
import { ModelBase } from './base.model';

export class NamedModel<TId = string>
    extends ModelBase<TId>
    implements NamedDto<TId>
{
    public name: string = '';

    public static override fromDto(dto: NamedDto) {
        const model = new NamedModel();
        model.id = dto.id;
        model.name = dto.name;

        return model;
    }
}
