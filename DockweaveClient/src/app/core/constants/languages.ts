export interface LanguageOption {
  code: string;
  label: string;
}

export const Languages: LanguageOption[] = [
  { code: 'pt-BR', label: 'Português' },
  { code: 'en-US', label: 'English' },
  { code: 'es-ES', label: 'Español' }
];

export const DefaultLanguage = 'pt-BR';
