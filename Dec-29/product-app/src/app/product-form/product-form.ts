import { Component, inject, OnInit, signal } from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ProductService } from '../services/product';

@Component({
  selector: 'app-product-form',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './product-form.html',
  styleUrl: './product-form.css'
})
export class ProductForm implements OnInit {

  private fb = inject(FormBuilder);
  private service = inject(ProductService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  productId: number | null = null;

  error = signal('');
  loading = signal(false);
  saving = signal(false);
  loadFailed = signal(false);

  form = this.fb.nonNullable.group({

    title: ['', Validators.required],

    description: [''],

    category: ['', Validators.required],

    price: [0, [
      Validators.required,
      Validators.min(0.01)
    ]],

    stock: [0, [
      Validators.required,
      Validators.min(0),
      Validators.pattern(/^\d+$/)
    ]],

    thumbnail: ['', [
      Validators.required,
      Validators.pattern(/^https?:\/\/\S+$/i)
    ]]

  });

  ngOnInit() {

    const id = this.route.snapshot.paramMap.get('id');

    if (id !== null) {

      this.productId = Number(id);

      if (!Number.isInteger(this.productId) || this.productId <= 0) {
        this.error.set('Invalid product ID.');
        this.loadFailed.set(true);
        return;
      }

      this.loading.set(true);

      this.service.getProduct(this.productId).subscribe({
        next: data => {
          this.form.patchValue(data);
          this.loading.set(false);
        },
        error: err => {
          this.error.set(
            err.status === 404
              ? 'Product not found.'
              : 'Unable to load product.'
          );
          this.loading.set(false);
          this.loadFailed.set(true);
        }
      });
    }
  }

  save() {

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    if (this.loading() || this.saving() || this.loadFailed()) {
      return;
    }

    this.saving.set(true);
    this.error.set('');

    const product = this.form.getRawValue();

    if (this.productId !== null) {

      this.service.updateProduct(this.productId, {
        id: this.productId,
        ...product
      }).subscribe({
        next: () => this.router.navigate(['/products']),
        error: err => {
          this.error.set(
            err.status === 404
              ? 'Product not found.'
              : 'Unable to update product.'
          );
          this.saving.set(false);
        }
      });

    } else {

      this.service.addProduct(product).subscribe({
        next: () => this.router.navigate(['/products']),
        error: () => {
          this.error.set('Unable to add product.');
          this.saving.set(false);
        }
      });

    }
  }
}