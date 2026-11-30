import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE } from './api-url';

@Injectable({ providedIn: 'root' })
export class NotificationApiService {
  private readonly http = inject(HttpClient);

  sendTest(): Observable<void> {
    return this.http.post<void>(`${API_BASE}/notifications/test`, {});
  }
}
