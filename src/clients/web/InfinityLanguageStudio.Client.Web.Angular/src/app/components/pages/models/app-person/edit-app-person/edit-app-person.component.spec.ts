import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EditAppPersonComponent } from './edit-app-person.component';

describe('EditAppPersonComponent', () => {
    let component: EditAppPersonComponent;
    let fixture: ComponentFixture<EditAppPersonComponent>;

    beforeEach(async () => {
        await TestBed.configureTestingModule({
            imports: [EditAppPersonComponent],
        }).compileComponents();

        fixture = TestBed.createComponent(EditAppPersonComponent);
        component = fixture.componentInstance;
        fixture.detectChanges();
    });

    it('should create', () => {
        expect(component).toBeTruthy();
    });
});
