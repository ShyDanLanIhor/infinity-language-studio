import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateUserByRoleComponent } from './create-user-by-role.component';

describe('CreateUserByRoleComponent', () => {
    let component: CreateUserByRoleComponent;
    let fixture: ComponentFixture<CreateUserByRoleComponent>;

    beforeEach(async () => {
        await TestBed.configureTestingModule({
            imports: [CreateUserByRoleComponent],
        }).compileComponents();

        fixture = TestBed.createComponent(CreateUserByRoleComponent);
        component = fixture.componentInstance;
        fixture.detectChanges();
    });

    it('should create', () => {
        expect(component).toBeTruthy();
    });
});
