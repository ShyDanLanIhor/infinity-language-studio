import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { GoogleMapsModule } from '@angular/google-maps';
import { GoogleMapsService } from '../../../../services/google/maps/google-maps.service';
import {
    FuturisticAlertComponent,
    FuturisticAlertType,
} from '../../../shared/alert/futuristic-alert/futuristic-alert.component';

@Component({
    standalone: true,
    selector: 'app-about',
    imports: [CommonModule, GoogleMapsModule, FuturisticAlertComponent],
    templateUrl: './about.component.html',
    styleUrl: './about.component.css',
})
export class AboutComponent {
    AlertType = FuturisticAlertType;

    zoom = 10;
    center: google.maps.LatLngLiteral = {
        lat: 49.989826822483984,
        lng: 24.260334432356437,
    };
    markers = [
        {
            position: {
                lat: 49.989826822483984,
                lng: 24.260334432356437,
            },
            title: 'Infinity Studio',
        },
    ];

    isGoogleMapsLoaded: boolean = false;

    constructor(private googleMapsService: GoogleMapsService) {}

    async ngOnInit() {
        this.isGoogleMapsLoaded = this.googleMapsService.isGoogleMapsLoaded;
    }
}
