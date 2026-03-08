import { NgClass } from '@angular/common';
import { Component, EventEmitter, Input, Output, Self } from '@angular/core';
import { NgControl } from '@angular/forms';

@Component({
    selector: 'app-underlined-password-input',
    standalone: true,
    imports: [NgClass],
    templateUrl: './underlined-password-input.component.html',
    styleUrl: './underlined-password-input.component.css',
})
export class UnderlinedPasswordInputComponent {
    @Input() _version: string = 'v1';
    @Input() _placeholder: string = '';
    @Input() _hint: string = '';
    @Input() _value: string = '';
    @Input() _disabled: boolean = false;
    @Input() _readOnly: boolean = false;
    @Output() blur: EventEmitter<void> = new EventEmitter<void>();
    onChange: (value: any) => void = () => {};
    onTouched: () => void = () => {};

    constructor(@Self() public controlDir: NgControl) {
        controlDir.valueAccessor = this;
    }

    ngOnInit(): void {
        const control = this.controlDir.control;
    }

    writeValue(value: any): void {
        value && this.controlDir.control?.setValue(value, { emitEvent: false });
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
}
