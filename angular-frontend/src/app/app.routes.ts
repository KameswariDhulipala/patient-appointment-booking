
import { Routes } from '@angular/router';

import { LoginComponent } from './pages/login/login.component';
import { DoctorLoginComponent } from './pages/doctor-login/doctor-login.component';
import { DoctorScheduleComponent } from './pages/doctor-schedule/doctor-schedule.component';
import { DoctorProfileSetupComponent } from './pages/doctor-profile-setup/doctor-profile-setup.component';
import { SetWorkingHoursComponent } from './pages/set-working-hours/set-working-hours.component';
import { MyAppointmentsComponent } from './pages/my-appointments/my-appointment.component';
import { BookAppointmentComponent } from './pages/book-appointment/book-appointment.component';
import { NotificationSettingsComponent } from './pages/notification-settings/notification-settings.component';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'doctor-login', component: DoctorLoginComponent },

  {
    path: 'doctor-schedule',
    component: DoctorScheduleComponent,
    data: { title: 'Doctor Schedule' }
  },

  { path: 'doctor-profile-setup', component: DoctorProfileSetupComponent },
  { path: 'set-working-hours', component: SetWorkingHoursComponent },
  { path: 'my-appointments', component: MyAppointmentsComponent },
  { path: 'book-appointment', component: BookAppointmentComponent },
  { path: 'notification-settings', component: NotificationSettingsComponent },

  { path: '**', redirectTo: 'login' }
];
