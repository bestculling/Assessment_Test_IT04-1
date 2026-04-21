import axios, { AxiosError } from 'axios';
import type {
  CreateUserResponse,
  UserFormState,
  ValidationErrorResponse,
} from '../types/user';

const baseURL = import.meta.env.VITE_USER_SERVICE_URL;

const http = axios.create({
  baseURL,
  timeout: 30_000,
  headers: { 'Content-Type': 'application/json' },
});

export async function createUser(state: UserFormState): Promise<CreateUserResponse> {
  const payload = {
    firstName: state.firstName.trim(),
    lastName: state.lastName.trim(),
    email: state.email.trim(),
    phone: state.phone.trim(),
    birthDay: state.birthDay,
    occupation: state.occupation,
    sex: state.sex,
    profileBase64: state.profileBase64,
    profileMimeType: state.profileMimeType,
    profileFileName: state.profileFileName,
  };
  const { data } = await http.post<CreateUserResponse>('/api/users', payload);
  return data;
}

export function extractErrorMessage(err: unknown): string {
  if (err instanceof AxiosError) {
    const body = err.response?.data as ValidationErrorResponse | undefined;
    if (body?.errors) {
      return Object.values(body.errors).flat().join('\n');
    }
    if (body?.message) return body.message;
    return err.message;
  }
  return (err as Error)?.message ?? 'Unknown error';
}
