import { Component, inject, signal } from '@angular/core';
import { ConverterService, DUMMY_MT103 } from './converter.service';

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
