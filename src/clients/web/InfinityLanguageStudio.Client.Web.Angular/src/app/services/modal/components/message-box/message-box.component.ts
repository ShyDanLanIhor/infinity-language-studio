import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';

export enum MessageBoxType {
    None,
    Success,
    Info,
    Warning,
    Danger,
}

export interface MessageBoxButton {
    label: string;
    onClick?: (close: () => void) => void;
}

export interface MessageBoxData {
    type?: MessageBoxType;
    title?: string;
    message: string;
    alertIconSrc?: string;
    closeIconSrc?: string;
    closeable?: boolean;
    buttons?: MessageBoxButton[];
}

@Component({
    selector: 'app-message-box',
    imports: [],
    templateUrl: './message-box.component.html',
    styleUrl: './message-box.component.css',
})
export class MessageBoxComponent {
    _alertIconSrc: string = '';
    _closeIconSrc: string = '';
    _containerClass: string = '';
    _alertIconClass: string = '';
    _closeIconClass: string = '';

    constructor(
        public dialogRef: MatDialogRef<MessageBoxComponent>,
        @Inject(MAT_DIALOG_DATA) public data: MessageBoxData,
    ) {}

    ngOnInit() {
        if (this.data.type == MessageBoxType.Success) {
            this._containerClass = 'alert-container-success';
            this._alertIconClass = 'alert-icon-success';
            this._closeIconClass = '';
            this._alertIconSrc =
                'assets/resources/services/modal/components/message-box/success.svg';
        } else if (this.data.type === MessageBoxType.Info) {
            this._containerClass = 'alert-container-info';
            this._alertIconClass = 'alert-icon-info';
            this._closeIconClass = '';
            this._alertIconSrc =
                'assets/resources/services/modal/components/message-box/info.svg';
        } else if (this.data.type === MessageBoxType.Warning) {
            this._containerClass = 'alert-container-warning';
            this._alertIconClass = 'alert-icon-warning';
            this._closeIconClass = '';
            this._alertIconSrc =
                'assets/resources/services/modal/components/message-box/warning.svg';
        } else if (this.data.type === MessageBoxType.Danger) {
            this._containerClass = 'alert-container-danger';
            this._alertIconClass = 'alert-icon-danger';
            this._closeIconClass = '';
            this._alertIconSrc =
                'assets/resources/services/modal/components/message-box/danger.svg';
        }

        if (this.data.closeIconSrc) {
            this._alertIconSrc = this.data.closeIconSrc;
        } else {
            if (this.data.closeable) {
                this._closeIconSrc =
                    'assets/resources/services/modal/components/message-box/close.svg';
            }
        }

        if (this.data.alertIconSrc) {
            this._alertIconSrc = this.data.alertIconSrc;
        }
    }

    close(): void {
        this.dialogRef.close();
    }
}
