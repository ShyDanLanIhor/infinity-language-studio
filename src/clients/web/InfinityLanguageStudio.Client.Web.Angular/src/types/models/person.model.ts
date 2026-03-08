import { PersonDto } from '../dtos/person.dto';
import { ModelBase } from './basic/base.model';

export class PersonModel extends ModelBase implements PersonDto {
    nickname?: string;
    prefix?: string;
    firstName?: string;
    middleName?: string;
    lastName?: string;
    patronymicName?: string;
    maidenName?: string;
    suffix?: string;

    public get fullName(): string {
        var fullName = `${this.lastName} ${this.firstName}`;

        if (this.patronymicName) {
            fullName += ` ${this.patronymicName}`;
        }

        return fullName;
    }

    public static override fromDto(dto: PersonDto): PersonModel {
        const person = new PersonModel();

        person.id = dto.id;
        person.nickname = dto.nickname;
        person.prefix = dto.prefix;
        person.firstName = dto.firstName;
        person.middleName = dto.middleName;
        person.lastName = dto.lastName;
        person.patronymicName = dto.patronymicName;
        person.maidenName = dto.maidenName;
        person.suffix = dto.suffix;

        return person;
    }
}
