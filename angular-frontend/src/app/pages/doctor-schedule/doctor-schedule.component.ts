
import { Component, OnInit } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import {
  AppointmentService,
  AppointmentDto
} from '../../services/appointment.service';

interface CalendarDay {
  date: Date;
  appointments: AppointmentDto[];
  isCurrentMonth: boolean;
}

@Component({
  selector: 'app-doctor-schedule',
  standalone: true,
  imports: [CommonModule, DatePipe],
  templateUrl: './doctor-schedule.component.html',
  styleUrls: ['./doctor-schedule.component.css']
})
export class DoctorScheduleComponent implements OnInit {

  appointments: AppointmentDto[] = [];

  // December 2026
  currentDate: Date = new Date(2026, 11, 1);

  viewMode: 'week' | 'month' = 'month';

  calendarDays: CalendarDay[] = [];

  loading: boolean = false;

  errorMessage: string = '';

  actionMessage: string = '';

  constructor(
    private appointmentService: AppointmentService
  ) { }

  ngOnInit(): void {
    this.loadAppointments();
  }

  // Load appointments from backend
  loadAppointments(): void {

    this.loading = true;
    this.errorMessage = '';

    const year = this.currentDate.getFullYear();
    const month = this.currentDate.getMonth() + 1;

    this.appointmentService
      .getMyAppointments(year, month)
      .subscribe({

        next: (data: AppointmentDto[]) => {

          try {

            this.appointments = Array.isArray(data) ? data : [];

            console.log(
              'FULL APPOINTMENT DETAILS:',
              JSON.stringify(this.appointments, null, 2)
            );

            this.buildCalendar();

            console.log(
              'Appointments loaded:',
              this.appointments
            );

          } catch (error) {

            console.error(
              'Error processing appointments:',
              error
            );

            this.errorMessage =
              'Unable to display appointments.';

          } finally {

            this.loading = false;

          }
        },

        error: (error) => {

          console.error(
            'Error loading appointments:',
            error
          );

          this.errorMessage =
            'Failed to load appointments. Please try again.';

          this.loading = false;

        }

      });
  }

  // Confirm appointment
  confirmAppointment(appointmentId: number): void {

    const confirmed = window.confirm(
      'Are you sure you want to confirm this appointment?'
    );

    if (!confirmed) {
      return;
    }

    this.actionMessage = '';

    this.appointmentService
      .confirmAppointment(appointmentId)
      .subscribe({

        next: (response) => {

          console.log(
            'Appointment confirmation response:',
            response
          );

          this.actionMessage =
            'Appointment confirmed successfully!';

          alert(this.actionMessage);

          this.loadAppointments();

        },

        error: (error) => {

          console.error(
            'Error confirming appointment:',
            error
          );

          this.actionMessage =
            error.error?.message ||
            'Unable to confirm appointment. Please try again.';

          alert(this.actionMessage);

        }

      });
  }

  // Reject appointment
  rejectAppointment(appointmentId: number): void {

    const rejected = window.confirm(
      'Are you sure you want to reject this appointment?'
    );

    if (!rejected) {
      return;
    }

    this.actionMessage = '';

    this.appointmentService
      .rejectAppointment(appointmentId)
      .subscribe({

        next: (response) => {

          console.log(
            'Appointment rejection response:',
            response
          );

          this.actionMessage =
            'Appointment rejected successfully!';

          alert(this.actionMessage);

          this.loadAppointments();

        },

        error: (error) => {

          console.error(
            'Error rejecting appointment:',
            error
          );

          this.actionMessage =
            error.error?.message ||
            'Unable to reject appointment. Please try again.';

          alert(this.actionMessage);

        }

      });
  }

  // Build calendar days
  buildCalendar(): void {

    this.calendarDays = [];

    const year = this.currentDate.getFullYear();
    const month = this.currentDate.getMonth();

    const firstDay = new Date(year, month, 1);
    const lastDay = new Date(year, month + 1, 0);

    const startingDayOfWeek = firstDay.getDay();

    // Previous month days
    for (let i = startingDayOfWeek - 1; i >= 0; i--) {

      const date = new Date(firstDay);

      date.setDate(date.getDate() - (i + 1));

      this.calendarDays.push({
        date: date,
        appointments: [],
        isCurrentMonth: false
      });

    }

    // Current month days
    for (let day = 1; day <= lastDay.getDate(); day++) {

      const date = new Date(year, month, day);

      const dayAppointments = this.appointments.filter(
        (a: any) => {

          const appointmentDate =
            a.appointmentDate || a.slot_date;

          if (!appointmentDate) {
            return false;
          }

          const datePart =
            String(appointmentDate).split('T')[0];

          return datePart === this.formatDate(date);

        }
      );

      this.calendarDays.push({
        date: date,
        appointments: dayAppointments,
        isCurrentMonth: true
      });

    }

    // Next month days
    const remainingDays =
      42 - this.calendarDays.length;

    for (let day = 1; day <= remainingDays; day++) {

      const date = new Date(year, month + 1, day);

      this.calendarDays.push({
        date: date,
        appointments: [],
        isCurrentMonth: false
      });

    }

    // Check December 4 appointment
    console.log(
      'December 4 appointments:',
      this.calendarDays.find(
        day =>
          this.formatDate(day.date) === '2026-12-04'
      )?.appointments
    );

    console.log(
      'Calendar days:',
      this.calendarDays
    );

  }

  // Previous month
  previousMonth(): void {

    this.currentDate = new Date(
      this.currentDate.getFullYear(),
      this.currentDate.getMonth() - 1,
      1
    );

    this.loadAppointments();

  }

  // Next month
  nextMonth(): void {

    this.currentDate = new Date(
      this.currentDate.getFullYear(),
      this.currentDate.getMonth() + 1,
      1
    );

    this.loadAppointments();

  }

  // Switch calendar view
  switchView(mode: 'week' | 'month'): void {

    this.viewMode = mode;

    this.buildCalendar();

  }

  // Format date
  formatDate(date: Date): string {

    const year = date.getFullYear();

    const month = String(
      date.getMonth() + 1
    ).padStart(2, '0');

    const day = String(
      date.getDate()
    ).padStart(2, '0');

    return `${year}-${month}-${day}`;

  }

}
