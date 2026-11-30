import { Injectable, inject } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { DefaultLanguage, Languages } from '../constants/languages';
import { StorageKeys } from '../constants/storage-keys';

@Injectable({ providedIn: 'root' })
export class LanguageService {
  private readonly translate = inject(TranslateService);

  readonly options = Languages;
  readonly current = this.translate.currentLang;

  init(): void {
    this.use(this.stored() ?? this.fromBrowser() ?? DefaultLanguage);
  }

  use(code: string): void {
    this.translate.use(code);
    document.documentElement.lang = code;
    try {
      localStorage.setItem(StorageKeys.language, code);
    } catch {
      return;
    }
  }

  private stored(): string | null {
    try {
      const value = localStorage.getItem(StorageKeys.language);
      return this.supported(value) ? value : null;
    } catch {
      return null;
    }
  }

  private fromBrowser(): string | null {
    const lang = navigator.language;
    const match = Languages.find((l) => l.code === lang || l.code.startsWith(lang.split('-')[0]));
    return match?.code ?? null;
  }

  private supported(code: string | null): code is string {
    return !!code && Languages.some((l) => l.code === code);
  }
}
