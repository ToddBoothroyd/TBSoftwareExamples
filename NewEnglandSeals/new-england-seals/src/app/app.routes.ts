import { Routes } from '@angular/router';
import {FamilyPhocidaeComponent} from './family-phocidae/family-phocidae.component';
import { WelcomeComponent } from './welcome/welcome.component';
import { SealsComponent } from './seals/seals.component';
import { MarineMammalsComponent } from './marine-mammals/marine-mammals.component';
import { ConservationComponent } from './conservation/conservation.component';
import { ErrorComponent } from './error/error.component';
import { IdentificationComponent } from './identification/identification.component';
import { GrayComponent } from './gray/gray.component';
import { HarborComponent } from './harbor/harbor.component';
import { SubscribeComponent } from './subscribe-component/subscribe-component';
import { BeardedComponent } from './bearded.component/bearded.component';
import { RingedComponent } from './ringed.component/ringed.component';
import { HarpComponent } from './harp.component/harp.component';
import { HoodedComponent } from './hooded.component/hooded.component';
import { ConditionsComponent } from './conditions.component/conditions.component';

export const WELCOME_ROUTE = 'welcome';
export const PHOCIDAE_ROUTE = 'phocidae';
export const MARINE_MAMMALS_ROUTE = 'marinemammals';
export const SEALS_ROUTE = 'seals';
export const CONSERVATION_ROUTE = 'conservation';
export const IDENTIFICATION_ROUTE = 'identification';
export const SUBSCRIBE_ROUTE = 'subscribe';
export const GRAY_ROUTE = 'gray';
export const HARBOR_ROUTE = 'harbor';
export const HOODED_ROUTE = 'hooded';
export const HARP_ROUTE = 'harp';
export const RINGED_ROUTE = 'ringed';
export const BEARDED_ROUTE = 'bearded';

export const routes: Routes = [
    {path: '', redirectTo: '/welcome', pathMatch: 'full'},
    {path: WELCOME_ROUTE, component: WelcomeComponent},
    {path: SUBSCRIBE_ROUTE, component: SubscribeComponent},
    {path: PHOCIDAE_ROUTE, component: FamilyPhocidaeComponent},
    {path: MARINE_MAMMALS_ROUTE, component: MarineMammalsComponent},
    {path: SEALS_ROUTE,
        children: [
            {path: '', component: SealsComponent},
            {path: GRAY_ROUTE, component: GrayComponent},
            {path: HARBOR_ROUTE, component: HarborComponent},
            {path: HOODED_ROUTE, component: HoodedComponent},
            {path: HARP_ROUTE, component: HarpComponent},
            {path: RINGED_ROUTE, component: RingedComponent},
            {path: BEARDED_ROUTE, component: BeardedComponent}
        ]
    },
    {path: CONSERVATION_ROUTE, component: ConservationComponent},
    {path: IDENTIFICATION_ROUTE, component: IdentificationComponent},
    {path: 'weather', component: ConditionsComponent},
    {path: '**', component: ErrorComponent}
];
