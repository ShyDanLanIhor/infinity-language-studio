import { Component } from '@angular/core';
import { FuturisticAlertType } from '../../../../shared/alert/futuristic-alert/futuristic-alert.component';
import {
    FormControl,
    FormGroup,
    ReactiveFormsModule,
    Validators,
} from '@angular/forms';
import { NewsItemService } from '../../../../../services/models/news-item/news-item.service';
import { ModalService } from '../../../../../services/modal/modal.service';
import { MessageBoxType } from '../../../../../services/modal/components/message-box/message-box.component';
import { NewsItemModel } from '../../../../../../types/models/news-item.model';
import { UnderlinedTextInputComponent } from '../../../../shared/input/underlined/underlined-text-input/underlined-text-input.component';
import { UnderlinedDatetimeLocalInputComponent } from '../../../../shared/input/underlined/underlined-datetime-local-input/underlined-datetime-local-input.component';
import { CommonModule } from '@angular/common';
import { MarkdownModule, MarkdownService } from 'ngx-markdown';
import { Router } from '@angular/router';
import { DataRequest } from '../../../../../../types/requests/basic/data.request';

@Component({
    standalone: true,
    selector: 'app-create-news-item',
    providers: [MarkdownService],
    imports: [
        CommonModule,
        MarkdownModule,
        ReactiveFormsModule,
        UnderlinedTextInputComponent,
        UnderlinedDatetimeLocalInputComponent,
    ],
    templateUrl: './create-news-item.component.html',
    styleUrl: './create-news-item.component.css',
})
export class CreateNewsItemComponent {
    AlertType = FuturisticAlertType;

    createNewsItemForm = new FormGroup({
        publishedDateTime: new FormControl<Date>(
            null!,
            Validators.compose([Validators.required]),
        ),
        name: new FormControl('', Validators.compose([Validators.required])),
        content: new FormControl('', Validators.compose([Validators.required])),
    });

    constructor(
        private newsItemService: NewsItemService,
        private modalService: ModalService,
        private router: Router,
    ) {}

    async createNewsItem() {
        const newsItemModel: NewsItemModel = new NewsItemModel();

        newsItemModel.name = this.createNewsItemForm.value.name!;
        newsItemModel.description = this.createNewsItemForm.value.content!;
        newsItemModel.publishedDateTime =
            this.createNewsItemForm.value.publishedDateTime!;

        const newsItemRequest: DataRequest<NewsItemModel> =
            new DataRequest<NewsItemModel>(newsItemModel);

        const newsItemResult =
            await this.newsItemService.create(newsItemRequest);

        if (newsItemResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not create news. ${newsItemResult.message ? `Cause: "${newsItemResult.message}"` : ''}`,
            });
            return;
        }

        await this.router.navigate(['/news']);
    }
}
