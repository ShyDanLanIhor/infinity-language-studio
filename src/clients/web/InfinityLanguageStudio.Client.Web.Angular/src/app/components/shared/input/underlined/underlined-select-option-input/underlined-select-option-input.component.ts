import { Component, EventEmitter, Input, Output, Self } from '@angular/core';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { OptionEntity } from '../../../../../../types/basic/option-entity.basic';

@Component({
    selector: 'app-underlined-select-option-input',
    standalone: true,
    imports: [],
    templateUrl: './underlined-select-option-input.component.html',
    styleUrl: './underlined-select-option-input.component.css',
    providers: [
        {
            provide: NG_VALUE_ACCESSOR,
            useExisting: UnderlinedSelectOptionInputComponent,
            multi: true,
        },
    ],
})
export class UnderlinedSelectOptionInputComponent {
    @Input() _version: string = 'v1';
    @Input() _placeholder: string = '';
    @Input() _hint: string = '';
    @Input() _selected: OptionEntity<any> | null = null;
    @Input() _options: OptionEntity<any>[] = [];
    @Input() _disabled: boolean = false;
    @Input() _readOnly: boolean = false;

    filteredOptions: OptionEntity<any>[] = [];

    ngOnInit(): void {
        this.filteredOptions = this._options;
    }

    onSearch(): void {
        if (this._options) {
            this.filteredOptions = this._options.filter((option) =>
                option.display.toLowerCase().includes(''),
            );
        }
    }

    setDisabledState(disabled: boolean): string {
        return disabled ? 'disabled' : '';
    }

    setReadonlyState(readonly: boolean): string {
        return readonly ? 'readOnly' : '';
    }

    updateInput(option: OptionEntity<any>): void {
        this._selected = option;
        this.onChange(option);
    }

    @Output() blur: EventEmitter<void> = new EventEmitter<void>();
    onChange: (value: any) => void = () => {};
    onTouched: () => void = () => {};

    registerOnChange(onChange: (value: any) => void): void {
        this.onChange = onChange;
    }

    registerOnTouched(onTouched: () => void): void {
        this.onTouched = onTouched;
    }

    writeValue(value: any): void {
        this._selected = value || [];
    }
}
