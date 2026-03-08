import { ChangeDetectorRef, Component } from '@angular/core';
import { NewsItemModel } from '../../../../../../types/models/news-item.model';
import {
    AuthService,
    CurrentUserModel,
} from '../../../../../services/auth/auth.service';
import { NewsItemService } from '../../../../../services/models/news-item/news-item.service';
import { ModalService } from '../../../../../services/modal/modal.service';
import { Router } from '@angular/router';
import { MessageBoxType } from '../../../../../services/modal/components/message-box/message-box.component';
import { IdRequest } from '../../../../../../types/requests/basic/id.request';
import { RunResult } from '../../../../../../types/outcome-result/run-result.result';
import { endOfWeek, format, isWithinInterval, startOfWeek } from 'date-fns';
import { MarkdownModule, MarkdownService } from 'ngx-markdown';
import { CommonModule } from '@angular/common';

@Component({
    standalone: true,
    selector: 'app-news-list',
    providers: [MarkdownService],
    imports: [CommonModule, MarkdownModule],
    templateUrl: './news-list.component.html',
    styleUrl: './news-list.component.css',
})
export class NewsListComponent {
    newsItems: NewsItemModel[] = [];
    currentUser: CurrentUserModel | null = null;

    constructor(
        private authService: AuthService,
        private newsItemService: NewsItemService,
        private modalService: ModalService,
        private router: Router,
        private cdRef: ChangeDetectorRef,
    ) {}

    async ngOnInit() {
        this.currentUser = this.authService.currentUser;

        await this.loadNewsItems();
    }

    async loadNewsItems() {
        let newsItemsResult: RunResult<NewsItemModel[]> = null!;

        if (this.currentUser?.isAdministrator) {
            newsItemsResult = await this.newsItemService.retrieveAll();
        } else {
            newsItemsResult = await this.newsItemService.getAllPublished();
        }

        if (newsItemsResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not get news. ${newsItemsResult.message ? `Cause: "${newsItemsResult.message}"` : ''}`,
            });

            return;
        }

        this.newsItems = newsItemsResult.value!;
    }

    getPublishedDateTime(date: Date): string {
        const now = new Date();
        const startOfCurrentWeek = startOfWeek(now, { weekStartsOn: 1 });
        const endOfCurrentWeek = endOfWeek(now, { weekStartsOn: 1 });

        if (
            isWithinInterval(date, {
                start: startOfCurrentWeek,
                end: endOfCurrentWeek,
            })
        ) {
            return format(date, "eeee 'at' HH:mm (dd.MM.yyyy)");
        } else {
            return format(date, 'dd.MM.yyyy HH:mm');
        }
    }

    async createNewsItem() {
        await this.router.navigate(['/news/create-news-item']);
    }

    async editNewsItem(newsItemId: string) {
        await this.router.navigate(['/news/edit-news-item'], {
            queryParams: { id: newsItemId },
        });
    }

    async deleteNewsItem(newsItemId: string) {
        const newsItemIdRequest = new IdRequest(newsItemId);

        var deleteNewsItemResult =
            await this.newsItemService.deleteById(newsItemIdRequest);

        if (deleteNewsItemResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not delete news. ${deleteNewsItemResult.message ? `Cause: "${deleteNewsItemResult.message}"` : ''}`,
            });
            return;
        }

        this.modalService.openMessageBox({
            type: MessageBoxType.Success,
            title: 'Success',
            message: `News item was deleted`,
        });

        this.newsItems = [];
        this.cdRef.markForCheck();
        await this.loadNewsItems();
    }
}
