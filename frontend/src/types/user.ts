export type Sex = 'Male' | 'Female';

export interface UserFormState {
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  profileBase64: string;
  profileFileName: string;
  profileMimeType: string;
  birthDay: string;
  occupation: string;
  sex: Sex | '';
}

export interface FieldErrors {
  firstName?: string;
  lastName?: string;
  email?: string;
  phone?: string;
  profileBase64?: string;
  birthDay?: string;
  occupation?: string;
  sex?: string;
}

export interface CreateUserResponse {
  id: number;
  message: string;
}

export interface ValidationErrorResponse {
  message: string;
  errors: Record<string, string[]>;
}
