import { ChangeDetectionStrategy, Component, DestroyRef, effect, inject, input, output, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TranslatePipe } from '@ngx-translate/core';
import { EMPTY, Subject, catchError, debounceTime, distinctUntilChanged, filter, switchMap, tap } from 'rxjs';
import { GeocodeResult } from '../../../core/models/geocode-result.model';
import { LocationService } from '../../../core/services/location.service';
import { IconComponent } from '../icon/icon.component';
import { SpinnerComponent } from '../spinner/spinner.component';

@Component({
  selector: 'app-place-autocomplete',
  imports: [TranslatePipe, IconComponent, SpinnerComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './place-autocomplete.component.html',
  styleUrl: './place-autocomplete.component.scss'
})
export class PlaceAutocompleteComponent {
  private readonly locations = inject(LocationService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly queries = new Subject<string>();

  readonly label = input.required<string>();
  readonly inputId = input.required<string>();
  readonly value = input('');
  readonly selected = output<GeocodeResult>();
  readonly cleared = output<void>();

  protected readonly text = signal('');
  protected readonly results = signal<GeocodeResult[]>([]);
  protected readonly open = signal(false);
  protected readonly loading = signal(false);

  constructor() {
    effect(() => this.text.set(this.value()));

    this.queries
      .pipe(
        debounceTime(350),
        distinctUntilChanged(),
        filter((query) => {
          const valid = query.trim().length >= 3;
          if (!valid) {
            this.results.set([]);
            this.open.set(false);
          }
          return valid;
        }),
        tap(() => this.loading.set(true)),
        switchMap((query) =>
          this.locations.geocode(query.trim()).pipe(
            catchError(() => {
              this.loading.set(false);
              this.results.set([]);
              return EMPTY;
            })
          )
        ),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((items) => {
        this.loading.set(false);
        this.results.set(items);
        this.open.set(true);
      });
  }

  protected typed(event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    this.text.set(value);
    this.cleared.emit();
    this.queries.next(value);
  }

  protected choose(item: GeocodeResult): void {
    this.text.set(item.label);
    this.open.set(false);
    this.selected.emit(item);
  }
}
