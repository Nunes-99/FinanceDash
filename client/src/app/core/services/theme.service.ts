import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private readonly STORAGE_KEY = 'financedash-dark-theme';
  private _isDark$ = new BehaviorSubject<boolean>(this.loadFromStorage());
  isDark$ = this._isDark$.asObservable();

  get isDark(): boolean {
    return this._isDark$.value;
  }

  constructor() {
    this.applyTheme(this._isDark$.value);
  }

  toggle(): void {
    const next = !this._isDark$.value;
    this._isDark$.next(next);
    this.applyTheme(next);
    localStorage.setItem(this.STORAGE_KEY, JSON.stringify(next));
  }

  private loadFromStorage(): boolean {
    try {
      const stored = localStorage.getItem(this.STORAGE_KEY);
      return stored ? JSON.parse(stored) : false;
    } catch {
      return false;
    }
  }

  private applyTheme(dark: boolean): void {
    if (dark) {
      document.body.classList.add('dark-theme');
    } else {
      document.body.classList.remove('dark-theme');
    }
  }
}
