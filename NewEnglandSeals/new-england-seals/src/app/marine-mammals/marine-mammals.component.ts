import { Component, signal } from '@angular/core';
import { SiteHeaderComponent } from '../site-header/site-header.component';

@Component({
  imports: [SiteHeaderComponent],
  selector: 'app-marine-mammals.component',
  styleUrl: './marine-mammals.component.css',
  templateUrl: './marine-mammals.component.html',
})
export class MarineMammalsComponent {
  private readonly title = signal('Marine Mammal Protections');
}
