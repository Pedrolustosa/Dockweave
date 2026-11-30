export const Permissions = {
  ProfileView: 'Profile.View',
  ProfileUpdate: 'Profile.Update',
  UsersView: 'Users.View',
  UsersCreate: 'Users.Create',
  UsersUpdate: 'Users.Update',
  UsersDelete: 'Users.Delete',
  RolesView: 'Roles.View',
  RolesCreate: 'Roles.Create',
  RolesUpdate: 'Roles.Update',
  RolesDelete: 'Roles.Delete',
  LocationView: 'Location.View',
  LocationSearch: 'Location.Search',
  LocationRoute: 'Location.Route'
} as const;

export const AllPermissions: string[] = Object.values(Permissions);
