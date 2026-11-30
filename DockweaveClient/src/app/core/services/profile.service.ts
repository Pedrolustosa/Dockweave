import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { UpdateProfileRequest } from '../models/update-profile-request.model';
import { UserProfile } from '../models/user-profile.model';
import { API_BASE } from './api-url';

@Injectable({ providedIn: 'root' })
export class ProfileService {
  private readonly http = inject(HttpClient);

  get(): Observable<UserProfile> {
    return this.http.get<UserProfile>(`${API_BASE}/auth/me`);
  }

  update(request: UpdateProfileRequest): Observable<UserProfile> {
    return this.http.put<UserProfile>(`${API_BASE}/auth/me`, request);
  }
}
