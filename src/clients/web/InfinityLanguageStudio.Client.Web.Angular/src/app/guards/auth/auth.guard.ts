import { inject } from '@angular/core';
import { CanActivateFn } from '@angular/router';
import { AuthService } from '../../services/auth/auth.service';

export const authGuard: CanActivateFn = (route, state) => {
    const authService = inject(AuthService);

    const user = authService.currentUser;

    if (!user) {
        return false;
    }

    const requiredRoles: string[] = route.data['roles'] || [];

    if (requiredRoles.length === 0) {
        return true;
    }

    return requiredRoles.some((role) => user.roles.includes(role));
};
