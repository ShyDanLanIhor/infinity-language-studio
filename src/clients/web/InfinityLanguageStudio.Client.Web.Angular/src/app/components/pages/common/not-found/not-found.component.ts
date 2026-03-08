import { Component } from '@angular/core';
import {
    FuturisticAlertComponent,
    FuturisticAlertType,
} from '../../../shared/alert/futuristic-alert/futuristic-alert.component';

@Component({
    selector: 'app-not-found',
    imports: [FuturisticAlertComponent],
    templateUrl: './not-found.component.html',
    styleUrl: './not-found.component.css',
})
export class NotFoundComponent {
    AlertType = FuturisticAlertType;

    constructor() {}
}
