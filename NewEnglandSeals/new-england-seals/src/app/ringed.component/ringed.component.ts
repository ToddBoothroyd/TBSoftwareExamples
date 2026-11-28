import { Component, signal } from '@angular/core';
import { SiteHeaderComponent } from '../site-header/site-header.component';
import { DataService } from '../services/data.service';
import { IPinniped } from '../models/pinniped.model';
import { TabsComponent } from '../tabs-component/tabs-component';

@Component({
  imports: [SiteHeaderComponent, TabsComponent],
  selector: 'app-ringed.component',
  styleUrl: './ringed.component.css',
  templateUrl: './ringed.component.html',
})
export class RingedComponent {
  private readonly title = signal(': Ringed Seals');
  seals: IPinniped[] = [];
  
  constructor(private dataService: DataService) {
  }

  ngOnInit() {
    this.seals = this.dataService.getPinnipeds();
  }
}
