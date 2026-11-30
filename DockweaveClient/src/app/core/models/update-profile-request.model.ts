import { UserAddress } from './user-address.model';

export interface UpdateProfileRequest {
  displayName: string;
  dateOfBirth: string | null;
  phoneNumber: string | null;
  profilePictureUrl: string | null;
  address: UserAddress | null;
}
