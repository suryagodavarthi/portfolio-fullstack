import { Route } from '@angular/router';
import { PortfolioComponent } from './components/portfolio/portfolio.component';

export const routes: Route[] = [
  { path: '', component: PortfolioComponent },
  { path: '**', redirectTo: '' }
];
