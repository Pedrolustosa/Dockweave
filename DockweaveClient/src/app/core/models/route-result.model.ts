import { Coordinate } from './coordinate.model';
import { TransportMode } from './transport-mode.model';

export interface RouteResult {
  distanceMeters: number;
  durationSeconds: number;
  geometry: Coordinate[];
  mode: TransportMode;
  provider: string;
}
