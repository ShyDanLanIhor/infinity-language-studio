import {
    Component,
    EventEmitter,
    Input,
    Output,
    SimpleChanges,
} from '@angular/core';
import { OptionEntity } from '../../../../../../types/basic/option-entity.basic';
import { NG_VALUE_ACCESSOR } from '@angular/forms';

@Component({
    selector: 'app-underlined-multi-select-option-input',
    imports: [],
    templateUrl: './underlined-multi-select-option-input.component.html',
    styleUrl: './underlined-multi-select-option-input.component.css',
    providers: [
        {
            provide: NG_VALUE_ACCESSOR,
            useExisting: UnderlinedMultiSelectOptionInputComponent,
            multi: true,
        },
    ],
})
export class UnderlinedMultiSelectOptionInputComponent {
    @Input() _version: string = 'v1';
    @Input() _placeholder: string = '';
    @Input() _hint: string = '';
    @Input() _selected: OptionEntity<any>[] = [];
    @Input() _options: OptionEntity<any>[] = [];
    @Input() _disabled: boolean = false;
    @Input() _readOnly: boolean = false;

    filteredOptions: OptionEntity<any>[] = [];

    ngOnInit(): void {
        this.filteredOptions = this._options;
    }

    ngOnChanges(changes: SimpleChanges): void {
        if (changes['_options']) {
            this.filteredOptions = this._options;
        }
    }

    onSearch(event: Event): void {
        const inputElement = event.target as HTMLInputElement;
        const query = inputElement.value;
        if (this._options) {
            this.filteredOptions = this._options.filter((option) =>
                option.display.toLowerCase().includes(query.toLowerCase()),
            );
        }
    }

    setDisabledState(disabled: boolean): string {
        return disabled ? 'disabled' : '';
    }

    setReadonlyState(readonly: boolean): string {
        return readonly ? 'readOnly' : '';
    }

    toggleOption(option: OptionEntity<any>): void {
        const index = this._selected.findIndex(
            (selected) => selected.value === option.value,
        );
        if (index > -1) {
            this._selected.splice(index, 1);
        } else {
            this._selected.push(option);
        }
        this.onChange(this._selected);
    }

    _isSelected(option: OptionEntity<any>): boolean {
        return this._selected.some(
            (selected) => selected.value === option.value,
        );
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
