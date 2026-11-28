import { Component, signal } from '@angular/core';
import { SiteHeaderComponent } from '../site-header/site-header.component';
import {Tabs, TabList, Tab, TabPanel, TabContent} from '@angular/aria/tabs';

@Component({
  imports: [SiteHeaderComponent, Tabs, TabList, Tab, TabPanel, TabContent],
  selector: 'app-conservation.component',
  styleUrl: './conservation.component.css',
  templateUrl: './conservation.component.html',
})
export class ConservationComponent {
  private readonly title = signal('Conservation');
}
