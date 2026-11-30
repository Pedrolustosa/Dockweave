import { ChangeDetectionStrategy, Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Coordinate } from '../../core/models/coordinate.model';
import { GeocodeResult } from '../../core/models/geocode-result.model';
import { RouteResult } from '../../core/models/route-result.model';
import { TransportMode } from '../../core/models/transport-mode.model';
import { TransportModeOption } from '../../core/models/transport-mode-option.model';
import { LocationService } from '../../core/services/location.service';
import { IconComponent } from '../../shared/components/icon/icon.component';
import { MapComponent } from '../../shared/components/map/map.component';
import { PlaceAutocompleteComponent } from '../../shared/components/place-autocomplete/place-autocomplete.component';
import { SpinnerComponent } from '../../shared/components/spinner/spinner.component';
import { distanceToPath, formatDistance, formatDuration } from '../../shared/utils/geo';

const OffRouteMeters = 60;
const MinRecalculateIntervalMs = 10000;

@Component({
  selector: 'app-maps',
  imports: [FormsModule, TranslatePipe, MapComponent, PlaceAutocompleteComponent, IconComponent, SpinnerComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './maps.component.html',
  styleUrl: './maps.component.scss'
})
export class MapsComponent implements OnInit, OnDestroy {
  private readonly locations = inject(LocationService);
  private readonly toastr = inject(ToastrService);
  private readonly translate = inject(TranslateService);

  protected readonly origin = signal<Coordinate | null>(null);
  protected readonly destination = signal<Coordinate | null>(null);
  protected readonly originLabel = signal('');
  protected readonly destinationLabel = signal('');
  protected readonly mode = signal<TransportMode>('Car');
  protected readonly modes = signal<TransportModeOption[]>([{ mode: 'Car', supported: true }]);
  protected readonly route = signal<RouteResult | null>(null);
  protected readonly position = signal<Coordinate | null>(null);
  protected readonly calculating = signal(false);
  protected readonly navigating = signal(false);

  private watchId: number | null = null;
  private lastRecalculation = 0;

  ngOnInit(): void {
    this.locations.transportModes().subscribe({ next: (modes) => this.modes.set(modes) });
  }

  ngOnDestroy(): void {
    this.stopWatching();
  }

  protected pickOrigin(item: GeocodeResult): void {
    this.origin.set({ latitude: item.latitude, longitude: item.longitude });
    this.originLabel.set(item.label);
    this.route.set(null);
  }

  protected pickDestination(item: GeocodeResult): void {
    this.destination.set({ latitude: item.latitude, longitude: item.longitude });
    this.destinationLabel.set(item.label);
    this.route.set(null);
  }

  protected useMyLocation(): void {
    if (!navigator.geolocation) {
      this.toastr.warning(this.translate.instant('maps.geolocationDenied'));
      return;
    }
    navigator.geolocation.getCurrentPosition(
      (result) => {
        const point = { latitude: result.coords.latitude, longitude: result.coords.longitude };
        this.origin.set(point);
        this.route.set(null);
        this.locations.reverse(point).subscribe({
          next: (found) => this.originLabel.set(found.label),
          error: () => this.originLabel.set(`${point.latitude.toFixed(5)}, ${point.longitude.toFixed(5)}`)
        });
      },
      () => this.toastr.warning(this.translate.instant('maps.geolocationDenied'))
    );
  }

  protected calculate(): void {
    const origin = this.origin();
    const destination = this.destination();
    if (!origin || !destination) {
      this.toastr.info(this.translate.instant('maps.pickBoth'));
      return;
    }
    this.calculating.set(true);
    this.locations.route(origin, destination, this.mode()).subscribe({
      next: (route) => {
        this.calculating.set(false);
        this.route.set(route);
      },
      error: () => this.calculating.set(false)
    });
  }

  protected toggleNavigation(): void {
    if (this.navigating()) {
      this.stopWatching();
      return;
    }
    if (!navigator.geolocation) {
      this.toastr.warning(this.translate.instant('maps.geolocationDenied'));
      return;
    }
    this.navigating.set(true);
    this.watchId = navigator.geolocation.watchPosition(
      (result) => this.onPosition({ latitude: result.coords.latitude, longitude: result.coords.longitude }),
      () => {
        this.toastr.warning(this.translate.instant('maps.geolocationDenied'));
        this.stopWatching();
      },
      { enableHighAccuracy: true, maximumAge: 2000 }
    );
  }

  protected distance(route: RouteResult): string {
    return formatDistance(route.distanceMeters);
  }

  protected duration(route: RouteResult): string {
    return formatDuration(route.durationSeconds);
  }

  private onPosition(point: Coordinate): void {
    this.position.set(point);
    const route = this.route();
    const destination = this.destination();
    if (!route || !destination) {
      return;
    }
    const now = Date.now();
    const offRoute = distanceToPath(point, route.geometry) > OffRouteMeters;
    if (!offRoute || now - this.lastRecalculation < MinRecalculateIntervalMs) {
      return;
    }
    this.lastRecalculation = now;
    this.origin.set(point);
    this.locations.route(point, destination, route.mode).subscribe({
      next: (next) => {
        this.route.set(next);
        this.toastr.info(this.translate.instant('maps.recalculated'));
      }
    });
  }

  private stopWatching(): void {
    if (this.watchId !== null) {
      navigator.geolocation.clearWatch(this.watchId);
      this.watchId = null;
    }
    this.navigating.set(false);
    this.position.set(null);
  }
}
