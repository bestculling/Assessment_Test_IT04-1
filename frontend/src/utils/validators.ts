import { z } from 'zod';
import type { FieldErrors, UserFormState } from '../types/user';

const EMAIL_RE = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
const PHONE_RE = /^0\d{8,9}$/;
const DATE_RE = /^(0[1-9]|[12]\d|3[01])\/(0[1-9]|1[0-2])\/\d{4}$/;

function isRealDate(dmy: string): boolean {
  const [d, m, y] = dmy.split('/').map(Number);
  const dt = new Date(y, m - 1, d);
  return dt.getFullYear() === y && dt.getMonth() === m - 1 && dt.getDate() === d;
}

const UserSchema = z.object({
  firstName: z.string().trim().min(1, 'First Name is required'),
  lastName: z.string().trim().min(1, 'Last Name is required'),
  email: z
    .string()
    .trim()
    .regex(EMAIL_RE, 'Please provide a valid Email'),
  phone: z
    .string()
    .trim()
    .regex(PHONE_RE, 'Please provide a valid Phone'),
  profileBase64: z.string().min(1, 'Please selected any profile'),
  birthDay: z
    .string()
    .regex(DATE_RE, 'Please provide a valid Birth Day')
    .refine(isRealDate, 'Please provide a valid Birth Day'),
  occupation: z.string().min(1, 'Please selected any Occupation'),
  sex: z
    .string()
    .refine((v: string) => v === 'Male' || v === 'Female', 'Please select Sex'),
});

export function validate(state: UserFormState): FieldErrors {
  const result = UserSchema.safeParse(state);
  if (result.success) return {};

  const errors: FieldErrors = {};
  for (const issue of result.error.issues) {
    const key = issue.path[0] as keyof FieldErrors;
    if (key && !errors[key]) errors[key] = issue.message;
  }
  return errors;
}
