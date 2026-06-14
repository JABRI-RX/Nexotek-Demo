export interface LoginUserDTO {
  email: string;
  password: string;
}


export interface LoginResponse {
  token: string;
  expiration: string;
}

export interface AuthUser {
  email: string;
  role: string;
}


export interface AuthContextType {
  token: string|null;
  user: AuthUser|null;
  login: (data: LoginResponse) => void;
  logout: () => void;
  isAuthenticated: boolean;
}