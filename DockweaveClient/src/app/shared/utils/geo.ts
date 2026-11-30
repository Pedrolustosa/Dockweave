import { Coordinate } from '../../core/models/coordinate.model';

const EarthRadiusMeters = 6371000;

const toRadians = (degrees: number): number => (degrees * Math.PI) / 180;

export function distanceBetween(a: Coordinate, b: Coordinate): number {
  const dLat = toRadians(b.latitude - a.latitude);
  const dLon = toRadians(b.longitude - a.longitude);
  const h =
    Math.sin(dLat / 2) ** 2 + Math.cos(toRadians(a.latitude)) * Math.cos(toRadians(b.latitude)) * Math.sin(dLon / 2) ** 2;
  return 2 * EarthRadiusMeters * Math.asin(Math.min(1, Math.sqrt(h)));
}

export function distanceToPath(point: Coordinate, path: Coordinate[]): number {
  if (!path.length) {
    return Number.POSITIVE_INFINITY;
  }
  return path.reduce((min, vertex) => Math.min(min, distanceBetween(point, vertex)), Number.POSITIVE_INFINITY);
}

export function formatDistance(meters: number): string {
  return meters >= 1000 ? `${(meters / 1000).toFixed(1)} km` : `${Math.round(meters)} m`;
}

export function formatDuration(seconds: number): string {
  const totalMinutes = Math.max(1, Math.round(seconds / 60));
  const hours = Math.floor(totalMinutes / 60);
  const minutes = totalMinutes % 60;
  return hours > 0 ? `${hours} h ${minutes} min` : `${minutes} min`;
}
