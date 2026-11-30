export interface AuthUser {
  id: string;
  email: string;
  displayName: string;
  dateOfBirth: string | null;
  roles: string[];
  permissions: string[];
}
