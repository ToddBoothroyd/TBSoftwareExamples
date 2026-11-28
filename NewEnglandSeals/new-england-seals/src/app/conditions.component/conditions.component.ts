import { Component, inject, effect } from '@angular/core';
import {toSignal} from '@angular/core/rxjs-interop';
import { ApiService } from '../services/api.service';

@Component({
  imports: [],
  selector: 'app-conditions',
  styleUrl: './conditions.component.css',
  templateUrl: './conditions.component.html',
})
export class ConditionsComponent {
  private weatherApi = inject(ApiService);
  weatherResponse = toSignal(this.weatherApi.getWaterTemperatures());

  constructor() {
    // 🔍 This will track and log the raw server response to your console
    effect(() => {
      console.log('Raw API Response:', this.weatherResponse());
    });
  }
}
