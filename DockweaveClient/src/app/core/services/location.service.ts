import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Coordinate } from '../models/coordinate.model';
import { GeocodeResult } from '../models/geocode-result.model';
import { Municipality } from '../models/municipality.model';
import { PostalCode } from '../models/postal-code.model';
import { RouteResult } from '../models/route-result.model';
import { State } from '../models/state.model';
import { TransportMode } from '../models/transport-mode.model';
import { TransportModeOption } from '../models/transport-mode-option.model';
import { API_BASE } from './api-url';

@Injectable({ providedIn: 'root' })
export class LocationService {
  private readonly http = inject(HttpClient);

  postalCode(cep: string): Observable<PostalCode> {
    return this.http.get<PostalCode>(`${API_BASE}/location/cep/${cep}`);
  }

  states(): Observable<State[]> {
    return this.http.get<State[]>(`${API_BASE}/location/states`);
  }

  municipalities(stateCode: string): Observable<Municipality[]> {
    return this.http.get<Municipality[]>(`${API_BASE}/location/states/${stateCode}/municipalities`);
  }

  geocode(query: string): Observable<GeocodeResult[]> {
    return this.http.post<GeocodeResult[]>(`${API_BASE}/location/geocode`, { query });
  }

  reverse(point: Coordinate): Observable<GeocodeResult> {
    return this.http.post<GeocodeResult>(`${API_BASE}/location/reverse-geocode`, point);
  }

  route(origin: Coordinate, destination: Coordinate, mode: TransportMode): Observable<RouteResult> {
    return this.http.post<RouteResult>(`${API_BASE}/location/routes`, { origin, destination, mode });
  }

  transportModes(): Observable<TransportModeOption[]> {
    return this.http.get<TransportModeOption[]>(`${API_BASE}/location/transport-modes`);
  }
}
