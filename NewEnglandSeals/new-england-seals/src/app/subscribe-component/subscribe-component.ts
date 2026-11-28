import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SiteHeaderComponent } from '../site-header/site-header.component';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { ContactService } from '../services/contact.service';
import { EncodeDecodeService } from '../services/encode-decode.service';
import {restrictedCharactersValidator} from '../validators/restricted-characters';

@Component({
  imports: [CommonModule, SiteHeaderComponent, ReactiveFormsModule],
  selector: 'app-subscribe-component',
  styleUrl: './subscribe-component.css',
  templateUrl: './subscribe-component.html',
})
export class SubscribeComponent {
  private contactService = inject(ContactService);
  private encodeDecodeService = inject(EncodeDecodeService);
  private fb = inject(FormBuilder);

  subscribeForm = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.minLength(2), restrictedCharactersValidator]],
    email: ['', [Validators.required, Validators.email]],
  });

  name = this.subscribeForm.controls.name;
  email = this.subscribeForm.controls.email;

  onSubmit() {
    if (this.subscribeForm.invalid) {
      this.subscribeForm.markAllAsTouched();
      return;
    }

    const subscription = this.subscribeForm.getRawValue();
    this.contactService.saveNewletterSubscription({
      ...subscription,
      name: this.encodeDecodeService.encodeString(subscription.name),
    });
    alert('Thank you for subscribing');
  }

  cancelClick() {
    this.subscribeForm.reset();
  }
}
