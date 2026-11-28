import { inject, Injectable } from '@angular/core';
import {HttpClient, HttpParams} from '@angular/common/http';
import {Observable, shareReplay} from 'rxjs';

export interface NoaaWaterTempData {
  /** Time: Date and time string of the observation (e.g., "YYYY-MM-DD HH:mm") */
  t: string;
  /** Value: The actual measured water level temperature string */
  v: string;
  /** Flags: Operational error metrics represented as a comma-separated string */
  f: string;
}

export interface NoaaMetadata {
  id: string;
  name: string;
  lat: string;
  lon: string;
}

export interface NoaaApiResponse {
  metadata: NoaaMetadata;
  data: NoaaWaterTempData[];
}

@Injectable({providedIn: 'root'})
export class ApiService {
    private http = inject(HttpClient);

    private apiUrl = 'https://api.tidesandcurrents.noaa.gov/api/prod/datagetter';
    private waterTemperatures$?: Observable<NoaaApiResponse>;

  getWaterTemperatures(): Observable<NoaaApiResponse> {
    if (this.waterTemperatures$) {
      return this.waterTemperatures$;
    }

    const params = new HttpParams()
        .set('date', 'today')
        .set('station', '8418150')             // Gosport Harbor, Isles of Shoals
        .set('product', 'water_temperature')
        .set('time_zone', 'gmt')
        .set('units', 'english')               // 'english' for Fahrenheit, 'metric' for Celsius
        .set('application', 'Angular_App')
        .set('format', 'json');

    this.waterTemperatures$ = this.http.get<NoaaApiResponse>(this.apiUrl, {params}).pipe(
      shareReplay({bufferSize: 1, refCount: false}),
    );
    return this.waterTemperatures$;
  }
}
