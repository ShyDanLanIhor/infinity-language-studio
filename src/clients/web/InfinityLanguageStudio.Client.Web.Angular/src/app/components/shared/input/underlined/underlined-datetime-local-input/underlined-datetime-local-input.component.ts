import { CommonModule, NgClass } from '@angular/common';
import {
    Component,
    EventEmitter,
    Input,
    Optional,
    Output,
    Self,
} from '@angular/core';
import { NgControl } from '@angular/forms';

@Component({
    selector: 'app-underlined-datetime-local-input',
    standalone: true,
    imports: [NgClass, CommonModule],
    templateUrl: './underlined-datetime-local-input.component.html',
    styleUrls: ['./underlined-datetime-local-input.component.css'],
})
export class UnderlinedDatetimeLocalInputComponent {
    @Input() _version: string = 'v1';
    @Input() _placeholder: string = '';
    @Input() _hint: string = '';
    @Input() _value: string = '';
    @Input() _disabled: boolean = false;
    @Input() _readOnly: boolean = false;
    @Output() blur: EventEmitter<void> = new EventEmitter<void>();

    onChange: (value: any) => void = () => {};
    onTouched: () => void = () => {};
    isValid: boolean = true;

    constructor(@Self() @Optional() public controlDir: NgControl) {
        if (controlDir) {
            controlDir.valueAccessor = this;
        }
    }

    ngOnInit(): void {}

    writeValue(value: any): void {
        value && this._value !== value && (this._value = value);
    }

    registerOnChange(onChange: (value: any) => void): void {
        this.onChange = onChange;
    }

    registerOnTouched(onTouched: () => void): void {
        this.onTouched = onTouched;
    }

    setDisabledState(disabled: boolean): string {
        return disabled ? 'disabled' : '';
    }

    setReadonlyState(readonly: boolean): string {
        return readonly ? 'readonly' : '';
    }

    setValidity(isValid: boolean): void {
        this.isValid = isValid;
    }
}
