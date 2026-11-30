export interface UserListItem {
  id: string;
  email: string;
  displayName: string;
  status: string;
  emailConfirmed: boolean;
  createdAtUtc: string;
  roles: string[];
}
