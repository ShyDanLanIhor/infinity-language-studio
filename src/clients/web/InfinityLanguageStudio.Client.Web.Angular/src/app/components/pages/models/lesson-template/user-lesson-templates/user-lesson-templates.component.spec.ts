import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserLessonTemplatesComponent } from './user-lesson-templates.component';

describe('UserLessonTemplatesComponent', () => {
    let component: UserLessonTemplatesComponent;
    let fixture: ComponentFixture<UserLessonTemplatesComponent>;

    beforeEach(async () => {
        await TestBed.configureTestingModule({
            imports: [UserLessonTemplatesComponent],
        }).compileComponents();

        fixture = TestBed.createComponent(UserLessonTemplatesComponent);
        component = fixture.componentInstance;
        fixture.detectChanges();
    });

    it('should create', () => {
        expect(component).toBeTruthy();
    });
});
