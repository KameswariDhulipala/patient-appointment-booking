
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DoctorScheduleService } from '../../services/doctor-schedule.services';

@Component({
  selector: 'app-doctor-schedule',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './doctor-schedule.component.html',
  styleUrl: './doctor-schedule.component.css'
})
export class DoctorScheduleComponent implements OnInit {

  // Doctor details
  doctorName: string =
    localStorage.getItem('doctorName') || 'Doctor';

  // Date filter
  selectedDate: string = '';

  // Loading status
  isLoading: boolean = false;

  // Error message
  errorMessage: string = '';

  // Appointment slots
  slots: any[] = [];

  // Patient names
  patientNames: { [key: number]: string } = {};

  constructor(
    private scheduleService: DoctorScheduleService
  ) {}

  // Load schedule when page opens
  ngOnInit(): void {
    this.loadDoctorSchedule();
  }

  // Fetch doctor schedule from backend
  loadDoctorSchedule(): void {

    const doctorId = Number(localStorage.getItem('doctorId'));

    if (!doctorId) {
      this.errorMessage = 'Doctor ID not found. Please log in again.';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';

    this.scheduleService.getDoctorSlots(doctorId).subscribe({

      next: (response: any) => {

        console.log('Doctor schedule:', response);

        this.slots = Array.isArray(response) ? response : [];

        this.isLoading = false;
      },

      error: (error: any) => {

        console.error('Schedule loading error:', error);

        this.errorMessage = 'Unable to load your schedule.';

        this.isLoading = false;
      }

    });
  }

  // Filter appointment slots by date
  get filteredSlots(): any[] {

    if (!this.selectedDate) {
      return this.slots;
    }

    return this.slots.filter(slot => {

      const slotDate = new Date(slot.slot_date)
        .toISOString()
        .split('T')[0];

      return slotDate === this.selectedDate;

    });
  }

  // Date filter method
  filterSlots(): void {
    this.errorMessage = '';
  }

  // Get patient name
  getPatientName(slotId: number): string {
    return this.patientNames[slotId] || 'Patient';
  }

  // Doctor logout
  onLogout(): void {

    localStorage.removeItem('doctorId');
    localStorage.removeItem('doctorName');
    localStorage.removeItem('token');

    window.location.href = '/doctor-login';
  }

}
