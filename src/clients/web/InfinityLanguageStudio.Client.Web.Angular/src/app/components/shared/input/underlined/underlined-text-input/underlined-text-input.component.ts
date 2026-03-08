import { NgClass } from '@angular/common';
import {
    Component,
    ElementRef,
    EventEmitter,
    Input,
    Optional,
    Output,
    Self,
} from '@angular/core';
import { NgControl } from '@angular/forms';

@Component({
    selector: 'app-underlined-text-input',
    standalone: true,
    imports: [NgClass],
    templateUrl: './underlined-text-input.component.html',
    styleUrls: ['./underlined-text-input.component.css'],
})
export class UnderlinedTextInputComponent {
    @Input() _version: string = 'v1';
    @Input() _placeholder: string = '';
    @Input() _hint: string = '';
    @Input() _value: string = '';
    @Input() _disabled: boolean = false;
    @Input() _readOnly: boolean = false;
    @Input() _multiline: boolean = false;
    @Output() blur: EventEmitter<void> = new EventEmitter<void>();

    onChange: (value: any) => void = () => {};
    onTouched: () => void = () => {};
    isValid: boolean = true;

    constructor(
        @Self() @Optional() public controlDir: NgControl,
        private el: ElementRef,
    ) {
        if (controlDir) {
            controlDir.valueAccessor = this;
        }
    }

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

    adjustTextareaHeight(): void {
        const textareaElement = this.el.nativeElement.querySelector('textarea');
        if (textareaElement) {
            textareaElement.style.height = 'auto';
            textareaElement.style.height = `${textareaElement.scrollHeight}px`;
        }
    }
}
