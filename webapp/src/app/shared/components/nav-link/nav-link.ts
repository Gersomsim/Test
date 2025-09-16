import { Component, input } from '@angular/core';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-nav-link',
  imports: [RouterModule],
  templateUrl: './nav-link.html',
})
export class NavLink {
  link = input.required<string[]>()
}
