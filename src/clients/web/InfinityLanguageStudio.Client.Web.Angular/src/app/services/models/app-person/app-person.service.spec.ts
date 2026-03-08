import { TestBed } from '@angular/core/testing';

import { AppPersonService } from './app-person.service';

describe('AppPersonService', () => {
    let service: AppPersonService;

    beforeEach(() => {
        TestBed.configureTestingModule({});
        service = TestBed.inject(AppPersonService);
    });

    it('should be created', () => {
        expect(service).toBeTruthy();
    });
});
