import { Component } from '@angular/core';
import {
  ReactiveFormsModule,
  FormGroup,
  FormControl,
  Validators,
  AbstractControl,
  ValidationErrors
} from '@angular/forms';

// Custom username validator
function noSpacesValidator(
  control: AbstractControl
): ValidationErrors | null {

  if (/\s/.test(control.value)) {
    return { noSpaces: true };
  }

  return null;
}

// Custom password matching validator
function passwordMatchValidator(
  control: AbstractControl
): ValidationErrors | null {

  const password = control.get('password')?.value;

  const confirmPassword =
    control.get('confirmPassword')?.value;

  if (password !== confirmPassword) {
    return { passwordMismatch: true };
  }

  return null;
}

function mobileNumberValidator(
  control: AbstractControl
): ValidationErrors | null {

  const mobile = control.value;

  if (!mobile) {
    return { mobileRequired: true };
  }

  if (!/^[0-9]{10}$/.test(mobile)) {
    return { invalidMobile: true };
  }

  if (mobile.startsWith('0')) {
    return { startsWithZero: true };
  }

  return null;
}

@Component({
  selector: 'app-account-registration',
  imports: [ReactiveFormsModule],
  templateUrl: './account-registration.html',
  styleUrl: './account-registration.css'
})
export class AccountRegistration {

  registrationForm = new FormGroup({

  username: new FormControl('', [
    Validators.required,
    noSpacesValidator
  ]),

  mobile: new FormControl('', [
    mobileNumberValidator
  ]),

  password: new FormControl('', [
    Validators.required
  ]),

  confirmPassword: new FormControl('', [
    Validators.required
  ])

}, {
  validators: passwordMatchValidator
});

  register() {
    if (this.registrationForm.valid) {
      alert('Account registered successfully!');
    }
  }

}