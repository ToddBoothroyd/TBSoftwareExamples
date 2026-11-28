import { Component, signal, inject } from '@angular/core';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';

@Component({
  imports: [RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  router = inject(Router);
  constructor() {
    this.router.events.subscribe(event => {
      if(event instanceof NavigationEnd) {
        console.log('Route Changed: ', event);
      }
    })
  }
}
