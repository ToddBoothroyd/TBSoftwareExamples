import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { WELCOME_ROUTE, SUBSCRIBE_ROUTE, PHOCIDAE_ROUTE, MARINE_MAMMALS_ROUTE, SEALS_ROUTE, CONSERVATION_ROUTE, IDENTIFICATION_ROUTE } from '../app.routes';
import { ConditionsComponent } from '../conditions.component/conditions.component';

@Component({
  imports: [RouterLink, RouterLinkActive, ConditionsComponent],
  selector: 'app-site-header',
  styleUrl: './site-header.component.css',
  templateUrl: './site-header.component.html',
})
export class SiteHeaderComponent {
  protected readonly WELCOME_ROUTE = WELCOME_ROUTE;
  protected readonly SUBSCRIBE_ROUTE = SUBSCRIBE_ROUTE;
  protected readonly PHOCIDAE_ROUTE = PHOCIDAE_ROUTE;
  protected readonly MARINE_MAMMALS_ROUTE = MARINE_MAMMALS_ROUTE;
  protected readonly CONSERVATION_ROUTE = CONSERVATION_ROUTE;
  protected readonly SEALS_ROUTE = SEALS_ROUTE;
  protected readonly IDENTIFICATION_ROUTE = IDENTIFICATION_ROUTE;
}
