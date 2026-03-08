import { NamedIdInfo } from '../basic/services/proxy/named-id-model-service-proxy-base.basic';
import { AppPersonDto } from '../dtos/app-person.dto';
import { PersonModel } from './person.model';

export class AppPersonModel extends PersonModel implements AppPersonDto {
    public user?: NamedIdInfo<string>;
    public userId: string;

    constructor() {
        super();
        this.userId = '';
    }

    public static override fromDto(dto: AppPersonDto): AppPersonModel {
        const appPerson = new AppPersonModel();

        appPerson.id = dto.id;
        appPerson.firstName = dto.firstName;
        appPerson.lastName = dto.lastName;
        appPerson.patronymicName = dto.patronymicName;

        if (dto.user) {
            appPerson.user = new NamedIdInfo<string>(dto.user);
        }

        appPerson.userId = dto.userId;

        return appPerson;
    }
}
