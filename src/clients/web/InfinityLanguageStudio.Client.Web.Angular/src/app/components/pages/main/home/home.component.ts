import { Component, ElementRef, ViewChild } from '@angular/core';
import * as THREE from 'three';
import { MTLLoader } from 'three/examples/jsm/loaders/MTLLoader.js';
import { OBJLoader } from 'three/examples/jsm/loaders/OBJLoader.js';

@Component({
    selector: 'app-home',
    standalone: true,
    imports: [],
    templateUrl: './home.component.html',
    styleUrl: './home.component.css',
})
export class HomeComponent {
    @ViewChild('logoContainer', { static: true }) logoContainer!: ElementRef;

    ngAfterViewInit(): void {
        const container = this.logoContainer.nativeElement;

        const scene = new THREE.Scene();

        const camera = new THREE.PerspectiveCamera(
            50,
            container.clientWidth / container.clientHeight,
            0.1,
            1000,
        );
        camera.position.set(0, 0, 3);

        const renderer = new THREE.WebGLRenderer({
            alpha: true,
            antialias: true,
        });
        renderer.setSize(container.clientWidth, container.clientHeight);
        container.appendChild(renderer.domElement);

        const light = new THREE.DirectionalLight(0xffffff, 1);
        light.position.set(5, 5, 5);
        scene.add(light);

        const mtlLoader = new MTLLoader();
        mtlLoader.load(
            '../assets/resources/3d/materials/infinity-studio-logo.mtl',
            (materials) => {
                materials.preload();

                const objLoader = new OBJLoader();
                objLoader.setMaterials(materials);
                objLoader.load(
                    '../assets/resources/3d/models/infinity-studio-logo.obj',
                    (obj) => {
                        obj.rotation.y = 0;
                        obj.rotation.x = Math.PI / 2;
                        obj.rotation.z = 0;

                        obj.scale.set(0.005, 0.005, 0.005);
                        obj.position.set(0, 0, 0);

                        scene.add(obj);

                        const animate = () => {
                            requestAnimationFrame(animate);

                            obj.rotation.z += 0.01;

                            renderer.render(scene, camera);
                        };

                        animate();
                    },
                    (xhr) =>
                        console.log(
                            (xhr.loaded / xhr.total) * 100 + '% loaded',
                        ),
                    (error) => console.error('Error loading OBJ:', error),
                );
            },
            (xhr) =>
                console.log(
                    'MTL loading: ' + (xhr.loaded / xhr.total) * 100 + '%',
                ),
            (error) => console.error('Error loading MTL:', error),
        );

        window.addEventListener('resize', () => {
            camera.aspect = container.clientWidth / container.clientHeight;
            camera.updateProjectionMatrix();
            renderer.setSize(container.clientWidth, container.clientHeight);
        });
    }
}
