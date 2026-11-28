import { Service } from '@angular/core';
import {nanoid} from 'nanoid';

@Service()
export class IdentifierService {

  generateUniqueId(idLength: number = 21): string {
    return nanoid();
  }

}
