
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { AppointmentService } from '../../services/appointment.service';
import { ConfirmDialogComponent } from '../../shared/confirm-dialog/confirm-dialog';

@Component({
  selector: 'app-my-appointments',
  standalone: true,
  imports: [CommonModule, DatePipe, RouterLink],
  templateUrl: './my-appointments.component.html',
  styleUrl: './my-appointment.component.css'
})
export class MyAppointmentsComponent implements OnInit {

  appointments: any[] = [];
  patientId: number;
  isLoading: boolean = false;

  constructor(
    private appointmentService: AppointmentService,
    private dialog: MatDialog,
    private cdr: ChangeDetectorRef
  ) {
    this.patientId = parseInt(localStorage.getItem('patientId') || '0');
  }

  ngOnInit(): void {
    this.loadAppointments();
  }

  loadAppointments(): void {
    this.isLoading = true;

    this.appointmentService.getPatientAppointments(this.patientId).subscribe(
      (data: any) => {

        console.log('PATIENT APPOINTMENTS FROM API:', data);

        this.appointments = (Array.isArray(data) ? data : [])
          .filter(
            (apt: any) => apt.status?.toLowerCase() !== 'cancelled'
          )
          .map((apt: any) => ({
            ...apt,
            slotDate: apt.appointmentDate,
            slotTime: apt.appointmentTime
          }));

        console.log('APPOINTMENTS DISPLAYED:', this.appointments);
        console.log('APPOINTMENT COUNT:', this.appointments.length);

        this.isLoading = false;

        this.cdr.detectChanges();
      },
      (error: any) => {
        console.error('Error loading appointments:', error);
        this.appointments = [];
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    );
  }

  openCancelDialog(appointmentId: number): void {

    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      width: '400px',
      data: {
        title: 'Cancel Appointment',
        message: 'Are you sure you want to cancel this appointment? The time slot will become available for other patients.',
        confirmText: 'Yes, Cancel',
        cancelText: 'Keep Appointment'
      }
    });

    dialogRef.afterClosed().subscribe((result: boolean) => {
      if (result) {
        this.cancelAppointment(appointmentId);
      }
    });
  }

  cancelAppointment(appointmentId: number): void {

    this.appointmentService.cancelAppointment(appointmentId).subscribe(
      (response: any) => {
        alert('Appointment cancelled successfully. The time slot is now available for others.');
        this.loadAppointments();
      },
      (error: any) => {
        console.error('Error cancelling appointment:', error);
        alert('Failed to cancel appointment. Please try again.');
      }
    );
  }
}
