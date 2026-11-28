import { Component, signal } from '@angular/core';
import { SiteHeaderComponent } from '../site-header/site-header.component';
import { DataService } from '../services/data.service';
import { IPinniped } from '../models/pinniped.model';
import { TabsComponent } from '../tabs-component/tabs-component';

@Component({
  imports: [SiteHeaderComponent, TabsComponent],
  selector: 'app-hooded.component',
  styleUrl: './hooded.component.css',
  templateUrl: './hooded.component.html',
})
export class HoodedComponent {
  private readonly title = signal(': Hooded Seals');
  seals: IPinniped[] = [];
  
  constructor(private dataService: DataService) {
  }

  ngOnInit() {
    this.seals = this.dataService.getPinnipeds();
  }
}
