import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

@Component({
  selector: 'app-product-details',
  imports: [RouterLink],
  templateUrl: './product-details.html',
  styleUrl: './product-details.css'
})
export class ProductDetails {

  route = inject(ActivatedRoute);

  id = this.route.snapshot.paramMap.get('id');
  name = this.route.snapshot.paramMap.get('name');

}