import { AuthUser } from './auth-user.model';

export interface AuthResult {
  token: string;
  expiresAtUtc: string;
  user: AuthUser;
}
