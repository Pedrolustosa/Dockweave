import { ChangeDetectionStrategy, Component, ElementRef, OnDestroy, afterNextRender, effect, input, viewChild } from '@angular/core';
import * as L from 'leaflet';
import { Coordinate } from '../../../core/models/coordinate.model';

const pin = (css: string): L.DivIcon =>
  L.divIcon({ className: '', html: `<div class="dock-pin ${css}"></div>`, iconSize: [18, 18], iconAnchor: [9, 9] });

@Component({
  selector: 'app-map',
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './map.component.html',
  styleUrl: './map.component.scss'
})
export class MapComponent implements OnDestroy {
  readonly origin = input<Coordinate | null>(null);
  readonly destination = input<Coordinate | null>(null);
  readonly route = input<Coordinate[]>([]);
  readonly position = input<Coordinate | null>(null);

  private readonly host = viewChild.required<ElementRef<HTMLDivElement>>('host');
  private map: L.Map | null = null;
  private readonly layers = L.layerGroup();
  private mapReady = false;

  constructor() {
    afterNextRender(() => {
      this.map = L.map(this.host().nativeElement, { zoomControl: true }).setView([-14.235, -51.925], 4);
      L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 19,
        attribution: '&copy; OpenStreetMap contributors'
      }).addTo(this.map);
      this.layers.addTo(this.map);
      this.mapReady = true;
      this.draw();
    });

    effect(() => {
      this.origin();
      this.destination();
      this.route();
      this.position();
      if (this.mapReady) {
        this.draw();
      }
    });
  }

  ngOnDestroy(): void {
    this.map?.remove();
    this.map = null;
  }

  private draw(): void {
    const map = this.map;
    if (!map) {
      return;
    }
    this.layers.clearLayers();
    const bounds: L.LatLngTuple[] = [];

    const origin = this.origin();
    if (origin) {
      L.marker([origin.latitude, origin.longitude], { icon: pin('dock-pin-origin') }).addTo(this.layers);
      bounds.push([origin.latitude, origin.longitude]);
    }

    const destination = this.destination();
    if (destination) {
      L.marker([destination.latitude, destination.longitude], { icon: pin('dock-pin-destination') }).addTo(this.layers);
      bounds.push([destination.latitude, destination.longitude]);
    }

    const route = this.route();
    if (route.length > 1) {
      const line = route.map((point): L.LatLngTuple => [point.latitude, point.longitude]);
      L.polyline(line, { color: '#38bdf8', weight: 6, opacity: 0.9 }).addTo(this.layers);
      bounds.push(...line);
    }

    const position = this.position();
    if (position) {
      L.marker([position.latitude, position.longitude], { icon: pin('dock-pin-me') }).addTo(this.layers);
    }

    if (bounds.length > 1) {
      map.fitBounds(L.latLngBounds(bounds), { padding: [40, 40] });
    } else if (bounds.length === 1) {
      map.setView(bounds[0], 15);
    }
  }
}
