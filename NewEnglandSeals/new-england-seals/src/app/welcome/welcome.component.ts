import { Component, signal } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-welcome.component',
  styleUrl: './welcome.component.css',
  templateUrl: './welcome.component.html',
})
export class WelcomeComponent {
  protected readonly title = signal('New England Seals');
  protected readonly subtitle = signal('Explore. Learn. Protect.');
  protected readonly description = signal('New England is home to two resident seals, the Gray Seal and the Harbor Seal, but also visited by transients: Hooded Seal, Harp Seal, and Ringed Seal. All are of the same family, Phocidae, and this site is your opportunity to learn about them, their protections, and conservation.');
}
