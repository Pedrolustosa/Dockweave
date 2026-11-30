import { Provider } from '@angular/core';
import { provideTranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';

export const toastrStub = {
  success: () => undefined,
  error: () => undefined,
  info: () => undefined,
  warning: () => undefined
};

export const testingProviders: Provider[] = [
  provideTranslateService({ fallbackLang: 'pt-BR', lang: 'pt-BR' }),
  { provide: ToastrService, useValue: toastrStub }
];
