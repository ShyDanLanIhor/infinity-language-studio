import { Component } from '@angular/core';
import { LessonService } from '../../../../../services/models/lesson/lesson.service';
import {
    AuthService,
    CurrentUserModel,
} from '../../../../../services/auth/auth.service';
import { ModalService } from '../../../../../services/modal/modal.service';
import { LessonModel } from '../../../../../../types/models/lesson.model';
import { MessageBoxType } from '../../../../../services/modal/components/message-box/message-box.component';
import { IdRequest } from '../../../../../../types/requests/basic/id.request';
import { Router } from '@angular/router';
import { endOfWeek, format, isWithinInterval, startOfWeek } from 'date-fns';

@Component({
    selector: 'app-user-lessons',
    imports: [],
    templateUrl: './user-lessons.component.html',
    styleUrl: './user-lessons.component.css',
})
export class UserLessonsComponent {
    lessons: LessonModel[] = [];
    currentUser: CurrentUserModel = null!;

    constructor(
        private authService: AuthService,
        private lessonService: LessonService,
        private modalService: ModalService,
        private router: Router,
    ) {}

    getLessonPlannedDateTime(date: Date): string {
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

    async ngOnInit() {
        const currentUser = this.authService.currentUser;

        if (!currentUser) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Info,
                title: 'Information',
                message: `Session ended`,
            });
            await this.router.navigate(['/']);
            return;
        }

        this.currentUser = currentUser;

        const lessonsIdRequest = new IdRequest(currentUser.id);

        var lessonsResult =
            await this.lessonService.getByUserId(lessonsIdRequest);

        if (lessonsResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not get lessons by user. ${lessonsResult.message ? `Cause: "${lessonsResult.message}"` : ''}`,
            });
            await this.router.navigate(['/not-found']);
            return;
        }

        this.lessons = lessonsResult.value!;
    }

    async createLesson() {
        await this.router.navigate(['/lesson/create-lesson']);
    }

    async goToLessonTemplates() {
        await this.router.navigate(['/lesson-template/user-lesson-templates']);
    }

    async editLesson(lessonId: string) {
        await this.router.navigate(['/lesson/edit-lesson'], {
            queryParams: { id: lessonId },
        });
    }

    async deleteLesson(lessonId: string) {
        const deleteLessonIdRequest = new IdRequest(lessonId);

        var deleteLessonResult = await this.lessonService.deleteById(
            deleteLessonIdRequest,
        );

        if (deleteLessonResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not delete lesson. ${deleteLessonResult.message ? `Cause: "${deleteLessonResult.message}"` : ''}`,
            });
            return;
        }

        this.lessons = this.lessons.filter((lesson) => lesson.id !== lessonId);

        this.modalService.openMessageBox({
            type: MessageBoxType.Success,
            title: 'Success',
            message: `Lesson was deleted`,
        });
    }
}
