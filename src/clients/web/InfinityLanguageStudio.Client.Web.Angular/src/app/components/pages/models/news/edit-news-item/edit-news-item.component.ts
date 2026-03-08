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
import { NewsItemModel } from '../../../../../../types/models/news-item.model';
import { MessageBoxType } from '../../../../../services/modal/components/message-box/message-box.component';
import { MarkdownModule, MarkdownService } from 'ngx-markdown';
import { CommonModule } from '@angular/common';
import { UnderlinedTextInputComponent } from '../../../../shared/input/underlined/underlined-text-input/underlined-text-input.component';
import { UnderlinedDatetimeLocalInputComponent } from '../../../../shared/input/underlined/underlined-datetime-local-input/underlined-datetime-local-input.component';
import { ActivatedRoute, Router } from '@angular/router';
import { IdRequest } from '../../../../../../types/requests/basic/id.request';
import { DataRequest } from '../../../../../../types/requests/basic/data.request';

@Component({
    selector: 'app-edit-news-item',
    providers: [MarkdownService],
    imports: [
        CommonModule,
        MarkdownModule,
        ReactiveFormsModule,
        UnderlinedTextInputComponent,
        UnderlinedDatetimeLocalInputComponent,
    ],
    templateUrl: './edit-news-item.component.html',
    styleUrl: './edit-news-item.component.css',
})
export class EditNewsItemComponent {
    AlertType = FuturisticAlertType;
    newsItemId: string = null!;

    editNewsItemForm = new FormGroup({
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
        private route: ActivatedRoute,
        private router: Router,
    ) {}

    async ngOnInit() {
        this.route.queryParams.subscribe((params) => {
            this.newsItemId = params['id'];
            if (this.newsItemId) {
                this.loadNewsItem(this.newsItemId);
            } else {
                this.router.navigate(['/not-found']);
            }
        });
    }

    async loadNewsItem(newsItemId: string) {
        const idRequest = new IdRequest(newsItemId);

        const newsItemResult =
            await this.newsItemService.retrieveById(idRequest);
        if (newsItemResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not get news item. ${newsItemResult.message ? `Cause: "${newsItemResult.message}"` : ''}`,
            });
            await this.router.navigate(['/not-found']);
            return;
        }

        const newsItem = newsItemResult.value!;

        this.editNewsItemForm.patchValue({
            name: newsItem.name,
            content: newsItem.description,
            publishedDateTime: newsItem.publishedDateTime,
        });
    }

    async editNewsItem() {
        const newsItemModel: NewsItemModel = new NewsItemModel();

        newsItemModel.id = this.newsItemId;
        newsItemModel.name = this.editNewsItemForm.value.name!;
        newsItemModel.description = this.editNewsItemForm.value.content!;
        newsItemModel.publishedDateTime =
            this.editNewsItemForm.value.publishedDateTime!;

        const newsItemRequest: DataRequest<NewsItemModel> =
            new DataRequest<NewsItemModel>(newsItemModel);

        const newsItemResult =
            await this.newsItemService.update(newsItemRequest);

        if (newsItemResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not edit news. ${newsItemResult.message ? `Cause: "${newsItemResult.message}"` : ''}`,
            });
            return;
        }

        await this.router.navigate(['/news']);
    }
}
