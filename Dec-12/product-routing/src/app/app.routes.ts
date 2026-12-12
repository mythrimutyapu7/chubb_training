// import { Routes } from '@angular/router';
// import { Home } from './home/home';
// import { Products } from './products/products';
// import { ProductDetails } from './product-details/product-details';
// import { About } from './about/about';

// export const routes: Routes = [
//   { path: '', component: Home },
//   { path: 'products', component: Products },
//   { path: 'products/:id', component: ProductDetails },
//   { path: 'about', component: About }
//   { path: '', redirectTo: 'products', pathMatch: 'full' },
//   { path: 'products', component: Products },
//   { path: 'product-details/:id/:name',component: ProductDetails },
// ];



import { Routes } from '@angular/router';
import { Products } from './products/products';
import { ProductDetails } from './product-details/product-details';
import { NotFound } from './not-found/not-found';

export const routes: Routes = [
  { path: '', redirectTo: 'products', pathMatch: 'full' },
  { path: 'products', component: Products },
  { path: 'product-details/:id/:name', component: ProductDetails },
  { path: '**', component: NotFound }
];