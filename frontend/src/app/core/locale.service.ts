import { Injectable, computed, signal } from '@angular/core';

export type Locale = 'en' | 'gu' | 'hi';

const labels: Record<Locale, Record<string, string>> = {
  en: {
    consult: 'Request Consultation',
    portal: 'Client Portal',
    contact: 'Contact',
    services: 'Services'
  },
  gu: {
    consult: 'Consultation Request',
    portal: 'Client Portal',
    contact: 'Contact',
    services: 'Services'
  },
  hi: {
    consult: 'Consultation Request',
    portal: 'Client Portal',
    contact: 'Contact',
    services: 'Services'
  }
};

@Injectable({ providedIn: 'root' })
export class LocaleService {
  private readonly selectedLocale = signal<Locale>('en');

  readonly locale = this.selectedLocale.asReadonly();
  readonly dictionary = computed(() => labels[this.selectedLocale()]);

  setLocale(locale: Locale): void {
    this.selectedLocale.set(locale);
  }
}

