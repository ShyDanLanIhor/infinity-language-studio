import { Injectable } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import {
    MessageBoxComponent,
    MessageBoxData,
} from './components/message-box/message-box.component';

@Injectable({
    providedIn: 'root',
})
export class ModalService {
    constructor(private dialog: MatDialog) {}

    openMessageBox(data: MessageBoxData, config?: MatDialogConfig<any>): void {
        const dialogConfig: MatDialogConfig<any> = {
            ...config,
            data,
        };
        this.dialog.open(MessageBoxComponent, dialogConfig);
    }
}
