import { Routes } from '@angular/router';
import { HomePage } from './pages/home-page/home-page';
import { ProductosPage } from './pages/productos-page/productos-page';
import { TestPage } from './pages/test-page/test-page';
import { PlazosPage } from './pages/plazos-page/plazos-page';

export const routes: Routes = [
  {path: '', component: HomePage,
    children: [
      {path: 'productos', component: ProductosPage},
      {path: 'test', component: TestPage},
      {path: 'plazos', component: PlazosPage},
    ]
  },
  {path: '**', redirectTo: ''},
];
