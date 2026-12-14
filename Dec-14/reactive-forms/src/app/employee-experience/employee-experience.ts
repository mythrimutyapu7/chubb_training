import { Component } from '@angular/core';
import {
  ReactiveFormsModule,
  FormGroup,
  FormControl,
  FormArray,
  Validators
} from '@angular/forms';

@Component({
  selector: 'app-employee-experience',
  imports: [ReactiveFormsModule],
  templateUrl: './employee-experience.html',
  styleUrl: './employee-experience.css'
})
export class EmployeeExperience {

  employeeForm = new FormGroup({

    name: new FormControl('', Validators.required),

    email: new FormControl('', [
      Validators.required,
      Validators.email
    ]),

    experiences: new FormArray<
      ReturnType<EmployeeExperience['createExperience']>
    >([])

  });

  get experiences() {
    return this.employeeForm.controls.experiences;
  }

  createExperience() {
    return new FormGroup({

      company: new FormControl('', Validators.required),

      designation: new FormControl('', Validators.required),

      years: new FormControl<number | null>(null, [
        Validators.required,
        Validators.min(0)
      ]),

      salary: new FormControl<number | null>(null, [
        Validators.required,
        Validators.min(0)
      ])

    });
  }

  addExperience() {
    this.experiences.push(this.createExperience());
  }

  removeExperience(index: number) {
    this.experiences.removeAt(index);
  }

  get totalCompanies() {
    return this.experiences.length;
  }

  get totalExperience() {
    return this.experiences.controls.reduce(
      (total, experience) =>
        total + (experience.controls.years.value ?? 0),
      0
    );
  }

  submitForm() {
    if (this.employeeForm.valid) {
      console.log(this.employeeForm.getRawValue());
      alert('Employee details submitted successfully!');
    }
  }

}