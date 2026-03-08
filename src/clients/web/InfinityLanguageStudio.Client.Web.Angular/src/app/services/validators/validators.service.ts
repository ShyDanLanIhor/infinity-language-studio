import { Injectable } from '@angular/core';
import { AbstractControl, ValidatorFn } from '@angular/forms';

@Injectable({
    providedIn: 'root',
})
export class ValidatorsService {
    matchRegex(pattern: RegExp | string): ValidatorsHelper {
        return new ValidatorsHelper((control: AbstractControl): boolean => {
            return pattern instanceof RegExp
                ? pattern.test(control.value)
                : RegExp(pattern).test(control.value);
        });
    }

    controlsMatch(
        firstControlName: string,
        secondControlName: string,
    ): ValidatorsHelper {
        return new ValidatorsHelper((control: AbstractControl): boolean => {
            const firstControl: string = control.get(firstControlName)?.value;
            const secondControl: string = control.get(secondControlName)?.value;
            return firstControl === secondControl;
        });
    }

    dateLessThan(
        firstControlName: string,
        secondControlName: string,
    ): ValidatorsHelper {
        return new ValidatorsHelper((control: AbstractControl): boolean => {
            const firstValue = control.get(firstControlName)?.value;
            const secondValue = control.get(secondControlName)?.value;

            if (!firstValue || !secondValue) {
                return true;
            }

            const firstDate = new Date(firstValue);
            const secondDate = new Date(secondValue);

            return firstDate < secondDate;
        });
    }

    dateGreaterThan(
        firstControlName: string,
        secondControlName: string,
    ): ValidatorsHelper {
        return new ValidatorsHelper((control: AbstractControl): boolean => {
            const firstValue = control.get(firstControlName)?.value;
            const secondValue = control.get(secondControlName)?.value;

            if (!firstValue || !secondValue) {
                return true;
            }

            const firstDate = new Date(firstValue);
            const secondDate = new Date(secondValue);

            return firstDate > secondDate;
        });
    }
}

class ValidatorsHelper {
    validatorFunction: (control: AbstractControl) => boolean | undefined;

    constructor(
        validatorFunction: (control: AbstractControl) => boolean | undefined,
    ) {
        this.validatorFunction = validatorFunction;
    }

    withName(errorKey: string): ValidatorFn {
        return (control: AbstractControl): { [key: string]: any } | null => {
            return this.validatorFunction(control)
                ? null
                : { [errorKey]: true };
        };
    }
}
