
import { Routes } from '@angular/router';

import { LoginComponent } from './pages/login/login.component';
import { DoctorLoginComponent } from './pages/doctor-login/doctor-login.component';
import { DoctorScheduleComponent } from './pages/doctor-schedule/doctor-schedule.component';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },
  {
    path: 'login',
    component: LoginComponent
  },
  {
    path: 'doctor-login',
    component: DoctorLoginComponent
  },
  {
    path: 'doctor-schedule',
    component: DoctorScheduleComponent
  }
];
