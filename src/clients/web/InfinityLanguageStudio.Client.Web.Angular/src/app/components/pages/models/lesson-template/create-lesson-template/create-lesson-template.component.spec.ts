import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateLessonTemplateComponent } from './create-lesson-template.component';

describe('CreateLessonTemplateComponent', () => {
    let component: CreateLessonTemplateComponent;
    let fixture: ComponentFixture<CreateLessonTemplateComponent>;

    beforeEach(async () => {
        await TestBed.configureTestingModule({
            imports: [CreateLessonTemplateComponent],
        }).compileComponents();

        fixture = TestBed.createComponent(CreateLessonTemplateComponent);
        component = fixture.componentInstance;
        fixture.detectChanges();
    });

    it('should create', () => {
        expect(component).toBeTruthy();
    });
});
