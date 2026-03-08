import { AppRoleDto } from '../dtos/app-role.dto';
import { ModelBase } from './basic/base.model';

export const ROLE_ADMINISTRATOR: string = 'Administrator';
export const ROLE_TEACHER: string = 'Teacher';
export const ROLE_STUDENT: string = 'Student';

export class AppRoleModel extends ModelBase implements AppRoleDto {
    public static override fromDto(dto: AppRoleDto): AppRoleModel {
        const appRole = new AppRoleModel();
        appRole.id = dto.id;

        return appRole;
    }
}
