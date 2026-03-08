import { Component } from '@angular/core';
import { LessonTemplateModel } from '../../../../../../types/models/lesson-template.model';
import {
    AuthService,
    CurrentUserModel,
} from '../../../../../services/auth/auth.service';
import { LessonTemplateService } from '../../../../../services/models/lesson-template/lesson-template.service';
import { ModalService } from '../../../../../services/modal/modal.service';
import { Router } from '@angular/router';
import { MessageBoxType } from '../../../../../services/modal/components/message-box/message-box.component';
import { IdRequest } from '../../../../../../types/requests/basic/id.request';

@Component({
    selector: 'app-user-lesson-templates',
    imports: [],
    templateUrl: './user-lesson-templates.component.html',
    styleUrl: './user-lesson-templates.component.css',
})
export class UserLessonTemplatesComponent {
    lessonTemplates: LessonTemplateModel[] = [];
    currentUser: CurrentUserModel = null!;

    constructor(
        private authService: AuthService,
        private lessonTemplateService: LessonTemplateService,
        private modalService: ModalService,
        private router: Router,
    ) {}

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

        const lessonTemplatesIdRequest = new IdRequest(currentUser.id);

        var lessonTemplatesResult =
            await this.lessonTemplateService.getByUserId(
                lessonTemplatesIdRequest,
            );

        if (lessonTemplatesResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not get lesson templates by user. ${lessonTemplatesResult.message ? `Cause: "${lessonTemplatesResult.message}"` : ''}`,
            });
            await this.router.navigate(['/not-found']);
            return;
        }

        this.lessonTemplates = lessonTemplatesResult.value!;
    }

    async createLessonTemplate() {
        await this.router.navigate(['/lesson-template/create-lesson-template']);
    }

    async createLesson(lessonTemplateId: string) {
        await this.router.navigate(['/lesson/create-lesson'], {
            queryParams: { templateId: lessonTemplateId },
        });
    }

    async goToUserLessons() {
        await this.router.navigate(['/lesson/user-lessons']);
    }

    async editLessonTemplate(lessonTemplateId: string) {
        await this.router.navigate(['/lesson-template/edit-lesson-template'], {
            queryParams: { id: lessonTemplateId },
        });
    }

    async deleteLessonTemplate(lessonTemplateId: string) {
        const deleteLessonTemplateIdRequest = new IdRequest(lessonTemplateId);

        var deleteLessonTemplateResult =
            await this.lessonTemplateService.deleteById(
                deleteLessonTemplateIdRequest,
            );

        if (deleteLessonTemplateResult.isFailed) {
            this.modalService.openMessageBox({
                type: MessageBoxType.Danger,
                title: 'Attention',
                message: `Could not delete lesson template. ${deleteLessonTemplateResult.message ? `Cause: "${deleteLessonTemplateResult.message}"` : ''}`,
            });
            return;
        }

        this.lessonTemplates = this.lessonTemplates.filter(
            (lessonTemplate) => lessonTemplate.id !== lessonTemplateId,
        );

        this.modalService.openMessageBox({
            type: MessageBoxType.Success,
            title: 'Success',
            message: `Lesson template was deleted`,
        });
    }
}
