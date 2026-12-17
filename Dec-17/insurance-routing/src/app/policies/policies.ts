import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-policies',
  imports: [RouterLink],
  templateUrl: './policies.html',
  styleUrl: './policies.css'
})
export class Policies {

  policies = [
    { id: 101, name: 'Health Insurance', premium: 15000 },
    { id: 102, name: 'Life Insurance', premium: 20000 },
    { id: 103, name: 'Vehicle Insurance', premium: 10000 },
    { id: 104, name: 'Home Insurance', premium: 12000 },
    { id: 105, name: 'Travel Insurance', premium: 5000 }
  ];

}