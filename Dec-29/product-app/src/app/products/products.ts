import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ProductService } from '../services/product';
import { Product } from '../models/product';

@Component({
  selector: 'app-products',
  imports: [RouterLink],
  templateUrl: './products.html',
  styleUrl: './products.css'
})
export class Products implements OnInit {

  private service = inject(ProductService);

  products = signal<Product[]>([]);
  error = signal('');
  loading = signal(true);

  ngOnInit() {
    this.loadProducts();
  }

  loadProducts() {
    this.loading.set(true);
    this.error.set('');

    this.service.getProducts().subscribe({
      next: data => {
        this.products.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Unable to load products.');
        this.loading.set(false);
      }
    });
  }

  deleteProduct(id: number) {

    if (!confirm('Are you sure you want to delete this product?')) {
      return;
    }

    this.service.deleteProduct(id).subscribe({
      next: () => this.loadProducts(),
      error: () => this.error.set('Unable to delete product.')
    });
  }
}