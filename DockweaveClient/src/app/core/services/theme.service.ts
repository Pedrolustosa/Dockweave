import { Injectable, signal } from '@angular/core';
import { StorageKeys } from '../constants/storage-keys';

export type Theme = 'dark' | 'light';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  readonly theme = signal<Theme>(this.initial());

  constructor() {
    this.apply(this.theme());
  }

  toggle(): void {
    this.set(this.theme() === 'dark' ? 'light' : 'dark');
  }

  set(theme: Theme): void {
    this.theme.set(theme);
    this.apply(theme);
    try {
      localStorage.setItem(StorageKeys.theme, theme);
    } catch {
      return;
    }
  }

  private apply(theme: Theme): void {
    document.documentElement.classList.toggle('dark', theme === 'dark');
  }

  private initial(): Theme {
    try {
      return localStorage.getItem(StorageKeys.theme) === 'light' ? 'light' : 'dark';
    } catch {
      return 'dark';
    }
  }
}
