import { UserAddress } from './user-address.model';

export interface UserProfile {
  id: string;
  email: string;
  displayName: string;
  dateOfBirth: string | null;
  phoneNumber: string | null;
  profilePictureUrl: string | null;
  status: string;
  emailConfirmed: boolean;
  createdAtUtc: string;
  updatedAtUtc: string;
  roles: string[];
  permissions: string[];
  address: UserAddress | null;
}
