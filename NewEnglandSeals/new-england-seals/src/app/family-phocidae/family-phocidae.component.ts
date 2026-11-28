import { Component, signal} from '@angular/core';
import { SiteHeaderComponent } from '../site-header/site-header.component';
import { Tabs, TabList, Tab, TabPanel, TabContent } from '@angular/aria/tabs';

@Component({
  imports: [SiteHeaderComponent, Tab, Tabs, TabPanel, TabContent, TabList],
  selector: 'app-family-phocidae.component',
  styleUrl: './family-phocidae.component.css',
  templateUrl: './family-phocidae.component.html',
})
export class FamilyPhocidaeComponent {
  private readonly title = signal('Family Phocidae');
}
