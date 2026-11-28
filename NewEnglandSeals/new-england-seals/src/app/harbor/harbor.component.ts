import { Component, signal } from '@angular/core';
import { SiteHeaderComponent } from '../site-header/site-header.component';
import { DataService } from '../services/data.service';
import { IPinniped } from '../models/pinniped.model';
import { TabsComponent } from '../tabs-component/tabs-component';

@Component({
  imports: [SiteHeaderComponent, TabsComponent],
  selector: 'app-harbor.component',
  styleUrl: './harbor.component.css',
  templateUrl: './harbor.component.html',
})
export class HarborComponent {
  private readonly title = signal(': Harbor Seals');
  seals: IPinniped[] = [];
  
  constructor(private dataService: DataService) {
  }

  ngOnInit() {
    this.seals = this.dataService.getPinnipeds();
  }
}
