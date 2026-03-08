import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateAppPersonComponent } from './create-app-person.component';

describe('CreateAppPersonComponent', () => {
    let component: CreateAppPersonComponent;
    let fixture: ComponentFixture<CreateAppPersonComponent>;

    beforeEach(async () => {
        await TestBed.configureTestingModule({
            imports: [CreateAppPersonComponent],
        }).compileComponents();

        fixture = TestBed.createComponent(CreateAppPersonComponent);
        component = fixture.componentInstance;
        fixture.detectChanges();
    });

    it('should create', () => {
        expect(component).toBeTruthy();
    });
});
