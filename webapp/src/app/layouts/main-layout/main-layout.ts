import { Component } from '@angular/core';
import { NavLink } from '../../shared/components/nav-link/nav-link';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-main-layout',
  imports: [NavLink, RouterModule],
  templateUrl: './main-layout.html',
})
export class MainLayout {
  mainMenu = [
    {
      name: 'Test',
      link: ['/test'],
    },
    {
      name: 'Product',
      link: ['/productos'],
    },
    {
      name: 'Plazos',
      link: ['/plazos'],
    },
  ]
}
