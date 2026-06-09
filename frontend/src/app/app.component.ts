import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { ChatWidgetComponent } from './shared/chat-widget/chat-widget.component';
import { Locale, LocaleService } from './core/locale.service';

@Component({
  selector: 'tri-root',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterOutlet, ChatWidgetComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent {
  private readonly localeService = inject(LocaleService);

  readonly locale = this.localeService.locale;
  readonly dictionary = this.localeService.dictionary;
  readonly portalLink = computed(() => `/${this.locale()}/portal`);
  readonly contactLink = computed(() => `/${this.locale()}/contact`);
  readonly homeLink = computed(() => `/${this.locale()}`);
  readonly adminLink = computed(() => `/${this.locale()}/admin`);
  readonly isMenuOpen = signal(false);
  readonly theme = signal<'light' | 'dark'>('light');

  constructor() {
    if (typeof window !== 'undefined' && typeof localStorage !== 'undefined') {
      const savedTheme = localStorage.getItem('trinetra-theme');
      const activeTheme = savedTheme === 'dark' ? 'dark' : 'light';
      this.theme.set(activeTheme);
      document.documentElement.classList.toggle('dark', activeTheme === 'dark');
    }
  }

  toggleMenu(): void {
    this.isMenuOpen.update((value) => !value);
  }

  closeMenu(): void {
    this.isMenuOpen.set(false);
  }

  toggleTheme(): void {
    const nextTheme = this.theme() === 'dark' ? 'light' : 'dark';
    this.setTheme(nextTheme);
  }

  setTheme(theme: 'light' | 'dark'): void {
    this.theme.set(theme);
    if (typeof window !== 'undefined' && typeof localStorage !== 'undefined') {
      localStorage.setItem('trinetra-theme', theme);
      document.documentElement.classList.toggle('dark', theme === 'dark');
    }
  }

  setLocale(locale: Locale): void {
    this.localeService.setLocale(locale);
  }
}

