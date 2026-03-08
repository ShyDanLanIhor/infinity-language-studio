import { Component, Input } from '@angular/core';

@Component({
    selector: 'app-shared-div-icon-dropdown',
    standalone: true,
    imports: [],
    template: `
        <div class="menu" tabindex="0">
            <img [attr.src]="src || undefined" [attr.alt]="alt || undefined" />
            <div class="options">
                <ng-content></ng-content>
            </div>
        </div>
    `,
    styleUrl: './shared-div-icon-dropdown.component.css',
})
export class SharedDivIconDropdownComponent {
    @Input() src: string | undefined;
    @Input() alt: string | undefined;
}
