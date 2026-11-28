import { Component, signal } from '@angular/core';
import { SiteHeaderComponent } from '../site-header/site-header.component';
import { DataService } from '../services/data.service';
import { IPinniped } from '../models/pinniped.model';
import { TabsComponent } from '../tabs-component/tabs-component';

@Component({
  imports: [SiteHeaderComponent, TabsComponent],
  selector: 'app-gray.component',
  styleUrl: './gray.component.css',
  templateUrl: './gray.component.html',
})
export class GrayComponent {
  private readonly title = signal(': Gray Seals');
  seals: IPinniped[] = [];
  
  constructor(private dataService: DataService) {
  }

  ngOnInit() {
    this.seals = this.dataService.getPinnipeds();
  }
}
