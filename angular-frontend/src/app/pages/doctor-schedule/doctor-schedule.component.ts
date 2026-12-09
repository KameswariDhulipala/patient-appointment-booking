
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

  // All appointments for the schedule table
  allAppointments: any[] = [];

  filteredAppointments: any[] = [];

  selectedDoctor: string = '';
  selectedDate: string = '';

  currentDate: Date = new Date(2026, 11, 1);

  viewMode: 'week' | 'month' = 'month';

  calendarDays: CalendarDay[] = [];

  loading: boolean = false;
  isLoading: boolean = false;

  errorMessage: string = '';
  actionMessage: string = '';

  constructor(
    private appointmentService: AppointmentService
  ) { }

  ngOnInit(): void {
    this.loadAppointments();
  }

  // Load logged-in doctor's calendar and all appointments for table
  loadAppointments(): void {

    this.loading = true;
    this.isLoading = true;
    this.errorMessage = '';

    const year = this.currentDate.getFullYear();
    const month = this.currentDate.getMonth() + 1;

    // Load logged-in doctor's calendar
    this.appointmentService
      .getMyAppointments(year, month)
      .subscribe({

        next: (data: AppointmentDto[]) => {

          this.appointments = Array.isArray(data) ? data : [];

          console.log(
            'Doctor calendar appointments:',
            this.appointments
          );

          this.buildCalendar();

          this.loading = false;
        },

        error: (error) => {

          console.error(
            'Error loading doctor calendar:',
            error
          );

          this.errorMessage =
            'Failed to load doctor calendar.';

          this.loading = false;
        }
      });

    // Load all doctors' appointments for the table
    this.appointmentService
      .getAllAppointments()
      .subscribe({

        next: (data: any[]) => {

          this.allAppointments = Array.isArray(data)
            ? data.map((appointment: any) => {

                const appointmentDate =
                  appointment.appointmentDate ||
                  appointment.slot_date ||
                  appointment.slotDate ||
                  appointment.appointment_date ||
                  '';

                const patientName =
                  appointment.patientName ||
                  appointment.patient_name ||
                  '';

                const doctorName =
                  appointment.doctorName ||
                  appointment.doctor_name ||
                  '';

                const appointmentTime =
                  appointment.appointmentTime ||
                  appointment.slot_time ||
                  appointment.slotTime ||
                  '';

                return {
                  ...appointment,

                  id: appointment.id,

                  doctorId:
                    appointment.doctorId ??
                    appointment.doctor_id,

                  patientName: patientName,
                  patient_name: patientName,

                  doctorName: doctorName,
                  doctor_name: doctorName,

                  appointmentDate: appointmentDate,
                  slot_date: appointmentDate,

                  appointmentTime: appointmentTime,
                  slot_time: appointmentTime,

                  status: appointment.status || ''
                };

              })
            : [];

          console.log(
            'All appointments for schedule table:',
            this.allAppointments
          );

          this.applyFilters();

          this.isLoading = false;
        },

        error: (error) => {

          console.error(
            'Error loading all appointments:',
            error
          );

          this.errorMessage =
            'Failed to load schedule table appointments.';

          this.isLoading = false;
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

  // Apply doctor and date filters to schedule table
  applyFilters(): void {

    this.filteredAppointments = this.allAppointments.filter(
      (appointment: any) => {

        const doctorId =
          appointment.doctorId ??
          appointment.doctor_id;

        const matchesDoctor =
          this.selectedDoctor === '' ||
          (
            doctorId != null &&
            Number(doctorId) === Number(this.selectedDoctor)
          );

        const appointmentDate = String(
          appointment.appointmentDate || ''
        ).split('T')[0];

        const matchesDate =
          this.selectedDate === '' ||
          appointmentDate === this.selectedDate;

        return matchesDoctor && matchesDate;
      }
    );

    console.log(
      'Selected doctor:',
      this.selectedDoctor
    );

    console.log(
      'Selected date:',
      this.selectedDate
    );

    console.log(
      'Filtered appointments:',
      this.filteredAppointments
    );
  }

  // Doctor filter change
  onDoctorChange(doctorId: string): void {

    this.selectedDoctor = doctorId;

    this.applyFilters();
  }

  // Date filter change
  onDateChange(date: string): void {

    this.selectedDate = date;

    this.applyFilters();
  }

  // Build calendar using logged-in doctor's appointments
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
        (appointment: any) => {

          const appointmentDate =
            appointment.appointmentDate ||
            appointment.slot_date;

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
