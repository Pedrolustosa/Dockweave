import { describe, expect, it } from 'vitest';
import { distanceBetween, distanceToPath, formatDistance, formatDuration } from './geo';

describe('geo utils', () => {
  it('returns zero distance for identical points', () => {
    const point = { latitude: -23.55, longitude: -46.63 };
    expect(distanceBetween(point, point)).toBe(0);
  });

  it('computes roughly 111 km per degree of latitude', () => {
    const meters = distanceBetween({ latitude: 0, longitude: 0 }, { latitude: 1, longitude: 0 });
    expect(meters).toBeGreaterThan(110000);
    expect(meters).toBeLessThan(112000);
  });

  it('measures distance to the nearest vertex of a path', () => {
    const path = [
      { latitude: 0, longitude: 0 },
      { latitude: 0, longitude: 0.01 }
    ];
    const near = distanceToPath({ latitude: 0, longitude: 0.0101 }, path);
    expect(near).toBeLessThan(20);
    expect(distanceToPath({ latitude: 0, longitude: 0 }, [])).toBe(Number.POSITIVE_INFINITY);
  });

  it('formats distance and duration', () => {
    expect(formatDistance(850)).toBe('850 m');
    expect(formatDistance(12345)).toBe('12.3 km');
    expect(formatDuration(30)).toBe('1 min');
    expect(formatDuration(3900)).toBe('1 h 5 min');
  });
});
