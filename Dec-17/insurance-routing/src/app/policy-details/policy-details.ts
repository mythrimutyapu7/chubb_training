import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-policy-details',
  imports: [],
  templateUrl: './policy-details.html',
  styleUrl: './policy-details.css'
})
export class PolicyDetails {

  route = inject(ActivatedRoute);

  router = inject(Router);

  policyId = Number(this.route.snapshot.paramMap.get('id'));

  policies = [
    { id: 101, name: 'Health Insurance', premium: 15000 },
    { id: 102, name: 'Life Insurance', premium: 20000 },
    { id: 103, name: 'Vehicle Insurance', premium: 10000 },
    { id: 104, name: 'Home Insurance', premium: 12000 },
    { id: 105, name: 'Travel Insurance', premium: 5000 }
  ];

  policy = this.policies.find(p => p.id === this.policyId);

  goBack() {
    this.router.navigate(['/policies']);
  }

}