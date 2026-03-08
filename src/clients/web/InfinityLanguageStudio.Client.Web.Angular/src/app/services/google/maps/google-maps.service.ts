import { Injectable } from '@angular/core';

@Injectable({
    providedIn: 'root',
})
export class GoogleMapsService {
    private isGoogleMapsLoadedInternal = false;

    get isGoogleMapsLoaded(): boolean {
        return this.isGoogleMapsLoadedInternal;
    }

    loadGoogleMaps(apiKey: string): Promise<void> {
        return new Promise<void>((resolve, reject) => {
            if (this.isGoogleMapsLoadedInternal) {
                console.log('Google Maps already loaded');
                resolve();
                return;
            }

            let script = document.createElement('script');
            script.type = 'text/javascript';
            script.src = `https://maps.googleapis.com/maps/api/js?key=${apiKey}`;
            script.onload = () => {
                console.log('Google Maps loaded');
                this.isGoogleMapsLoadedInternal = true;
                resolve();
            };
            script.onerror = (error) => reject(error);
            document.getElementsByTagName('head')[0].appendChild(script);
        });
    }
}
