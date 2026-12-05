
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { AppointmentSlotService } from '../../services/appointment-slot.service';
import { DoctorService } from '../../services/doctor.services';

@Component({
  selector: 'app-book-appointment',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './book-appointment.component.html',
  styleUrls: ['./book-appointment.component.css']
})
export class BookAppointmentComponent implements OnInit {

  doctors: any[] = [];
  selectedDoctorId: number | null = null;
  selectedDate: string = '';
  availableSlots: any[] = [];
  selectedSlot: any = null;
  loading: boolean = false;
  errorMessage: string = '';

  constructor(
    private appointmentSlotService: AppointmentSlotService,
    private doctorService: DoctorService
  ) {}

  ngOnInit(): void {
    this.loadDoctors();
  }

  // Get selected doctor's name
  get selectedDoctorName(): string {
    const doctor = this.doctors.find(
      d => Number(d.id) === Number(this.selectedDoctorId)
    );

    return doctor ? doctor.name : '';
  }

  loadDoctors(): void {
    this.doctorService.getAllDoctors().subscribe({
      next: (data) => {
        this.doctors = data;
      },
      error: (error) => {
        this.errorMessage = 'Failed to load doctors';
        console.error(error);
      }
    });
  }

  onDoctorChange(): void {
    this.availableSlots = [];
    this.selectedSlot = null;
    this.errorMessage = '';
  }

  onDateChange(): void {
    this.availableSlots = [];
    this.selectedSlot = null;

    if (this.selectedDoctorId !== null && this.selectedDate) {
      this.loading = true;
      this.errorMessage = '';

      this.appointmentSlotService
        .getAvailableSlots(
          this.selectedDoctorId,
          new Date(this.selectedDate)
        )
        .subscribe({
          next: (data) => {
            this.availableSlots = data;
            this.loading = false;
          },
          error: (error) => {
            this.errorMessage = 'Failed to load available slots';
            this.loading = false;
            console.error(error);
          }
        });
    }
  }

  selectSlot(slot: any): void {
    this.selectedSlot = slot;
  }

  confirmBooking(): void {
    if (this.selectedSlot) {
      console.log('Booking confirmed for slot:', this.selectedSlot);

      // Appointment creation API will be added next.
    }
  }
}
