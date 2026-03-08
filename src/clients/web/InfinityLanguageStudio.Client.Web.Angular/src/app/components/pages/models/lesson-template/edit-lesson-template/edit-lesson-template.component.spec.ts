import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EditLessonTemplateComponent } from './edit-lesson-template.component';

describe('EditLessonTemplateComponent', () => {
    let component: EditLessonTemplateComponent;
    let fixture: ComponentFixture<EditLessonTemplateComponent>;

    beforeEach(async () => {
        await TestBed.configureTestingModule({
            imports: [EditLessonTemplateComponent],
        }).compileComponents();

        fixture = TestBed.createComponent(EditLessonTemplateComponent);
        component = fixture.componentInstance;
        fixture.detectChanges();
    });

    it('should create', () => {
        expect(component).toBeTruthy();
    });
});
