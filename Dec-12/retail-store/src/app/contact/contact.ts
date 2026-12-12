import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-contact',
  imports: [FormsModule],
  templateUrl: './contact.html',
  styleUrl: './contact.css'
})
export class Contact {

  name = '';
  email = '';
  phone = '';
  message = '';

  submitted = false;

  submitForm() {
    console.log({
      name: this.name,
      email: this.email,
      phone: this.phone,
      message: this.message
    });

    this.submitted = true;
  }

}