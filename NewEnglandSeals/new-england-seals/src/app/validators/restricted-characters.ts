import { AbstractControl, ValidationErrors } from '@angular/forms';

export function restrictedCharactersValidator(control: AbstractControl): ValidationErrors | null {
  //Note: Better case to have white list
  const restrictedCharacters = /[!@#$%^&*(),.?":{}|<>]/;
  const value = control.value;

  if (value && restrictedCharacters.test(value)) {
    return { restrictedCharacters: true };
  }

  return null;
}