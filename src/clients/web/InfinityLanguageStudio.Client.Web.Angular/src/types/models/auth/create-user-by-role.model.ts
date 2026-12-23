import { SignUpModel } from './sign-up.model';

export class CreateUserByRoleModel extends SignUpModel {
    public role: string;

    constructor(
        username: string,
        email: string,
        password: string,
        role: string,
    ) {
        super(username, email, password);
        this.role = role;
    }
}
