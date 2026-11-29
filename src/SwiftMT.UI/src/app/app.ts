import { Component, effect, inject, signal } from '@angular/core';
import { ConverterService, DUMMY_MT103 } from './converter.service';

type Theme = 'dark' | 'light';
const THEME_KEY = 'theme';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  private readonly converter = inject(ConverterService);

  protected readonly input = signal(DUMMY_MT103);
  protected readonly output = signal('');
  protected readonly warnings = signal<string[]>([]);
  protected readonly errors = signal<string[]>([]);
  protected readonly theme = signal<Theme>(localStorage.getItem(THEME_KEY) === 'light' ? 'light' : 'dark');

  constructor() {
    effect(() => {
      const theme = this.theme();
      document.documentElement.dataset['theme'] = theme;
      localStorage.setItem(THEME_KEY, theme);
    });
  }

  protected toggleTheme() {
    this.theme.update((t) => (t === 'dark' ? 'light' : 'dark'));
  }

  protected onInput(event: Event) {
    this.input.set((event.target as HTMLTextAreaElement).value);
  }

  protected loadSample() {
    this.input.set(DUMMY_MT103);
  }

  protected async convert() {
    const result = await this.converter.convert(this.input());
    this.output.set(result.xml ?? '');
    this.warnings.set(result.warnings);
    this.errors.set(result.errors);
  }
}
