import { AbstractControl, ValidationErrors } from '@angular/forms';

export function getErrorMessage(control: AbstractControl | null, label: string): string {
  if (!control || !control.errors || !control.touched) {
    return '';
  }

  if (control.errors['required']) {
    return `${label} is required.`;
  }
  if (control.errors['email']) {
    return `${label} must be a valid email.`;
  }
  if (control.errors['minlength']) {
    return `${label} must be at least ${control.errors['minlength'].requiredLength} characters.`;
  }

  return `${label} is invalid.`;
}

export function serverErrorsToMap(errors?: Record<string, string[]>): Record<string, string> {
  if (!errors) return {};
  return Object.fromEntries(
    Object.entries(errors).map(([key, messages]) => [key.toLowerCase(), messages[0]])
  );
}
