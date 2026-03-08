import { Component, Input } from '@angular/core';

@Component({
    selector: 'app-futuristic-alert',
    standalone: true,
    imports: [],
    templateUrl: './futuristic-alert.component.html',
    styleUrl: './futuristic-alert.component.css',
})
export class FuturisticAlertComponent {
    @Input() _type: FuturisticAlertType = FuturisticAlertType.None;
    @Input() _alertIconSrc: string = '';
    @Input() _closeIconSrc: string = '';
    @Input() _closeable: boolean = false;
    _containerClass: string = '';
    _alertIconClass: string = '';
    _closeIconClass: string = '';

    ngOnInit() {
        if (this._type == FuturisticAlertType.Success) {
            this._containerClass = 'alert-container-success';
            this._alertIconClass = 'alert-icon-success';
            this._closeIconClass = '';
            this._alertIconSrc =
                'assets/resources/components/shared/futuristic-alert/success.svg';
        } else if (this._type == FuturisticAlertType.Info) {
            this._containerClass = 'alert-container-info';
            this._alertIconClass = 'alert-icon-info';
            this._closeIconClass = '';
            this._alertIconSrc =
                'assets/resources/components/shared/futuristic-alert/info.svg';
        } else if (this._type == FuturisticAlertType.Warning) {
            this._containerClass = 'alert-container-warning';
            this._alertIconClass = 'alert-icon-warning';
            this._closeIconClass = '';
            this._alertIconSrc =
                'assets/resources/components/shared/futuristic-alert/warning.svg';
        } else if (this._type == FuturisticAlertType.Danger) {
            this._containerClass = 'alert-container-danger';
            this._alertIconClass = 'alert-icon-danger';
            this._closeIconClass = '';
            this._alertIconSrc =
                'assets/resources/components/shared/futuristic-alert/danger.svg';
        }

        if (this._closeIconSrc != '') {
            this._closeable = true;
        } else {
            if (this._closeable == true) {
                this._closeIconSrc =
                    'assets/resources/components/shared/futuristic-alert/close.svg';
            }
        }
    }
}

export enum FuturisticAlertType {
    None,
    Success,
    Info,
    Warning,
    Danger,
}
