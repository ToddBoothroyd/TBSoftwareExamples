import { Injectable} from '@angular/core';
import { IPinniped } from '../models/pinniped.model';
import allPinnipeds  from '../data/seal-data.json';

@Injectable({
  providedIn: 'root'
})
export class DataService {

    getPinnipeds() : IPinniped[] {
        return allPinnipeds;
    }
}
