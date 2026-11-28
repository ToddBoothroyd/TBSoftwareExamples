import { Component, computed, input } from '@angular/core';
import {Tabs, TabList, Tab, TabPanel, TabContent} from '@angular/aria/tabs';
import { IPinniped } from '../models/pinniped.model';
import {MatTableModule} from '@angular/material/table';

@Component({
  imports: [Tabs, TabList, Tab, TabPanel, TabContent, MatTableModule],
  selector: 'app-tabs-component',
  styleUrl: './tabs-component.css',
  templateUrl: './tabs-component.html',
})
export class TabsComponent {
  pinniped = input.required<IPinniped>();
  displayedColumns = ['property', 'value'];
  propertyRows = computed(() => {
    const pinniped = this.pinniped();
    return [
      { property: 'Name', value: pinniped.name },
      { property: 'Parvorder', value: pinniped.parvorder },
      { property: 'Family', value: pinniped.family },
      { property: 'Genus', value: pinniped.genus },
      { property: 'Male weight', value: pinniped.maleWeight },
      { property: 'Female weight', value: pinniped.femaleWeight },
      { property: 'Male length', value: pinniped.maleLength },
      { property: 'Female length', value: pinniped.femaleLength },
      { property: 'Male pattern', value: pinniped.malePattern },
      { property: 'Female pattern', value: pinniped.femalePattern },
      { property: 'Dimorphic', value: pinniped.dimorphic ? 'Yes' : 'No' },
      { property: 'Characteristics', value: pinniped.characteristics.join(', ') },
    ];
  });
}
