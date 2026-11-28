import { Injectable } from '@angular/core';
import { IContact } from '../models/contact.model';
import { IdentifierService } from './identifier.service';

@Injectable({
  providedIn: 'root'
})
export class ContactService {

    constructor(private identifierService: IdentifierService) {}
    saveNewletterSubscription(newsletterContact: Partial<IContact>): void {
        let newContact: IContact = {...newsletterContact, id: this.identifierService.generateUniqueId()} as IContact;
        console.log('This call would go to an API endpoint for saving newsletter subscription ', newContact);
    }
}
