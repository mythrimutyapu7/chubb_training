import { Routes } from '@angular/router';
import { Products } from './products/products';
import { ProductDetails } from './product-details/product-details';
import { ProductForm } from './product-form/product-form';
import { NotFound } from './not-found/not-found';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'products',
    pathMatch: 'full'
  },
  {
    path: 'products',
    component: Products
  },
  {
    path: 'products/add',
    component: ProductForm
  },
  {
    path: 'products/edit/:id',
    component: ProductForm
  },
  {
    path: 'products/:id',
    component: ProductDetails
  },
  {
    path: '**',
    component: NotFound
  }
];