export interface User {
  id: string;
  username: string;
  displayName: string;
  email: string;
}

export interface AuthResponse {
  accessToken: string;
  expiresAt: string;
  user: User;
  roles: string[];
  permissions: string[];
}

export interface MeResponse extends User {
  roles: string[];
  permissions: string[];
}

export interface Role {
  id: string;
  name: string;
  description: string;
  permissions: string[];
}

export interface Permission {
  id: string;
  code: string;
  description: string;
}

export interface AdGroupMapping {
  id: string;
  adGroupName: string;
  roleId: string;
  roleName: string;
}
