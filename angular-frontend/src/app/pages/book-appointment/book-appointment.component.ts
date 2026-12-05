
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { AppointmentService } from '../../services/appointment.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-book-appointment',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './book-appointment.component.html',
  styleUrls: ['./book-appointment.component.css']
})
export class BookAppointmentComponent implements OnInit {

  doctors: any[] = [];
  availableSlots: any[] = [];

  selectedDoctorId: number | null = null;
  selectedDate: string = '';
  selectedSlot: any = null;
  selectedDoctor: any = null;

  currentPatientId: number | null = null;

  isLoading: boolean = false;

  // Today's date for date picker
  today: string = new Date().toISOString().split('T')[0];

  // Booking confirmation details
  confirmationNumber: string = '';
  appointmentId: number | null = null;
  bookingInProgress: boolean = false;

  // Error messages
  bookingError: string = '';
  errorMessage: string = '';

  constructor(
    private appointmentService: AppointmentService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    this.currentPatientId = this.authService.getCurrentPatientId();
    this.loadDoctors();
  }

  // Load all doctors
  loadDoctors(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.appointmentService.getDoctors().subscribe({
      next: (data: any[]) => {
        this.doctors = data;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading doctors:', error);
        this.isLoading = false;
        this.errorMessage = 'Failed to load doctors.';
      }
    });
  }

  // Select doctor
  onDoctorSelected(): void {
    this.selectedDate = '';
    this.availableSlots = [];
    this.selectedSlot = null;

    this.selectedDoctor = this.doctors.find(
      d => Number(d.id) === Number(this.selectedDoctorId)
    );

    this.confirmationNumber = '';
    this.appointmentId = null;
    this.bookingError = '';
    this.errorMessage = '';
  }

  // Load available slots
  onDateSelected(): void {

    if (!this.selectedDoctorId || !this.selectedDate) {
      return;
    }

    this.selectedSlot = null;
    this.availableSlots = [];
    this.isLoading = true;
    this.bookingError = '';
    this.errorMessage = '';

    this.appointmentService.getAvailableSlots(
      this.selectedDoctorId,
      this.selectedDate
    ).subscribe({
      next: (data: any[]) => {
        this.availableSlots = data;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading slots:', error);
        this.isLoading = false;
        this.errorMessage = 'Failed to load available slots.';
      }
    });
  }

  // Select appointment slot
  onSlotSelected(slot: any): void {
    this.selectedSlot = slot;
    this.confirmationNumber = '';
    this.appointmentId = null;
    this.bookingError = '';
    this.errorMessage = '';
  }

  // Cancel selected appointment
  cancelSelection(): void {
    this.selectedSlot = null;
    this.confirmationNumber = '';
    this.appointmentId = null;
    this.bookingError = '';
    this.errorMessage = '';
  }

  // Confirm appointment booking
  confirmBooking(): void {

    if (!this.currentPatientId) {
      this.bookingError = 'Please log in as a patient before booking.';
      return;
    }

    if (!this.selectedSlot) {
      this.bookingError = 'Please select an appointment slot.';
      return;
    }

    // Get slot ID
    const slotId = Number(
      this.selectedSlot.id ?? this.selectedSlot.slotId
    );

    if (!Number.isInteger(slotId) || slotId <= 0) {
      console.error('Invalid selected slot:', this.selectedSlot);
      this.bookingError =
        'Invalid appointment slot ID. Please select another slot.';
      return;
    }

    this.bookingInProgress = true;
    this.bookingError = '';
    this.errorMessage = '';

    this.appointmentService.bookAppointment(
      this.currentPatientId,
      slotId
    ).subscribe({

      next: (response: any) => {

        this.confirmationNumber = response.confirmationNumber;
        this.appointmentId = response.appointmentId;

        this.bookingInProgress = false;

        this.selectedSlot = null;
        this.selectedDate = '';
        this.availableSlots = [];
      },

      error: (error) => {

        console.error('Booking failed:', error);

        this.bookingError =
          error.error?.message ||
          error.error ||
          'Booking failed. Please try again.';

        this.bookingInProgress = false;
      }
    });
  }
}
