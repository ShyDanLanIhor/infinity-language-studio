import { PersonNamingIdInfo } from '../basic/services/proxy/person-naming-id-model-service-proxy-base.basic';
import { AppUserDto } from '../dtos/app-user.dto';
import {
    ROLE_ADMINISTRATOR,
    ROLE_STUDENT,
    ROLE_TEACHER,
} from './app-role.model';
import { ModelBase } from './basic/base.model';

export class AppUserModel extends ModelBase implements AppUserDto {
    public person?: PersonNamingIdInfo<string>;
    public userName?: string;
    public email?: string;
    public emailConfirmed: boolean;
    public isRolesLoaded: boolean = false;
    public roles: string[] = [];

    constructor() {
        super();
        this.emailConfirmed = false;
    }

    public get isAdministrator(): boolean {
        return this.roles.includes(ROLE_ADMINISTRATOR);
    }

    public get isTeacher(): boolean {
        return this.roles.includes(ROLE_TEACHER);
    }

    public get isStudent(): boolean {
        return this.roles.includes(ROLE_STUDENT);
    }

    public static override fromDto(dto: AppUserDto): AppUserModel {
        const appUser = new AppUserModel();
        appUser.id = dto.id;
        appUser.userName = dto.userName;
        appUser.email = dto.email;
        appUser.emailConfirmed = dto.emailConfirmed;
        appUser.isRolesLoaded = dto.isRolesLoaded;
        appUser.roles = dto.roles;

        if (dto.person) {
            appUser.person = new PersonNamingIdInfo(dto.person);
        }

        return appUser;
    }
}
