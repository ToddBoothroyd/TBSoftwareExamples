import { Component, signal } from '@angular/core';
import { SiteHeaderComponent } from '../site-header/site-header.component';
import { RouterLink } from '@angular/router';
import { GRAY_ROUTE, HARBOR_ROUTE, HOODED_ROUTE, HARP_ROUTE, RINGED_ROUTE, BEARDED_ROUTE } from '../app.routes';

@Component({
  imports: [SiteHeaderComponent, RouterLink],
  selector: 'app-seals.component',
  styleUrl: './seals.component.css',
  templateUrl: './seals.component.html',
})
export class SealsComponent {
  private readonly title = signal('The Seals');
  GRAY_ROUTE = GRAY_ROUTE;
}
