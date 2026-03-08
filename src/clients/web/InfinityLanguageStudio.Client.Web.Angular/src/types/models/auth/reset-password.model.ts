export class ResetPasswordModel {
    public userId: string;
    public token: string;
    public password: string;

    constructor(userId: string, token: string, password: string) {
        this.userId = userId;
        this.token = token;
        this.password = password;
    }
}
