import { Component, signal } from '@angular/core';
import { SiteHeaderComponent } from '../site-header/site-header.component';
import { DataService } from '../services/data.service';
import { IPinniped } from '../models/pinniped.model';
import { TabsComponent } from '../tabs-component/tabs-component';

@Component({
  imports: [SiteHeaderComponent,TabsComponent],
  selector: 'app-bearded.component',
  styleUrl: './bearded.component.css',
  templateUrl: './bearded.component.html',
})
export class BeardedComponent {
private readonly title = signal(': Bearded Seals');
  seals: IPinniped[] = [];
  
  constructor(private dataService: DataService) {
  }

  ngOnInit() {
    this.seals = this.dataService.getPinnipeds();
  }

}
