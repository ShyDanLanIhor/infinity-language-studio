import { KeyValue } from '@angular/common';
import { CanActivateFn } from '@angular/router';

export const queryParamsGuard: CanActivateFn = (route, state) => {
    const queryParams: KeyValue<string, string | undefined>[] =
        route.data['queryParams'] || [];

    let isMatched: boolean = true;

    queryParams.forEach((element) => {
        const paramValue = route.queryParams[element.key];
        if (element.value === undefined) {
            if (paramValue === undefined) {
                isMatched = false;
            }
        } else if (element.value !== paramValue) {
            isMatched = false;
        }
    });

    return isMatched;
};
