import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../../services/auth/auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
    const token = inject(AuthService).getToken();
    console.debug('[authInterceptor] token:', token);

    const newReq = req.clone({
        setHeaders: {
            Authorization: `Bearer ${token}`,
        },
    });
    console.debug('[authInterceptor] outgoing Authorization:', newReq.headers.get('Authorization'));

    return next(newReq);
};
