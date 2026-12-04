
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { forkJoin } from 'rxjs';

import { DoctorService } from '../../services/doctor.services';
import { WorkingHoursService } from '../../services/working-hours.service';

interface Doctor {
  id: number;
  name: string;
  email: string;
  specialty: string;
}

interface WorkingDay {
  startTime: string;
  endTime: string;
  isClosed: boolean;
}

@Component({
  selector: 'app-set-working-hours',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './set-working-hours.component.html',
  styleUrls: ['./set-working-hours.component.css']
})
export class SetWorkingHoursComponent implements OnInit {

  doctors: Doctor[] = [];

  selectedDoctorId: number | null = null;

  daysOfWeek: string[] = [
    'Monday',
    'Tuesday',
    'Wednesday',
    'Thursday',
    'Friday',
    'Saturday',
    'Sunday'
  ];

  workingHours: { [key: string]: WorkingDay } = {};

  confirmationMessage = '';
  isLoading = false;

  constructor(
    private doctorService: DoctorService,
    private workingHoursService: WorkingHoursService
  ) {}

  ngOnInit(): void {
    this.initializeWorkingHours();
    this.loadDoctors();
  }

  // Load all doctors
  loadDoctors(): void {

    this.doctorService.getAllDoctors().subscribe({

      next: (data: Doctor[]) => {

        console.log('Doctors API response:', data);

        this.doctors = data;

        console.log('Doctor count:', this.doctors.length);
        console.log('First doctor:', this.doctors[0]);
        console.log('First doctor name:', this.doctors[0]?.name);

      },

      error: (error) => {

        console.error('Error loading doctors:', error);

        this.confirmationMessage =
          'Unable to load doctors. Please try again.';

      }

    });

  }

  // Initialize default working hours
  initializeWorkingHours(): void {

    this.daysOfWeek.forEach(day => {

      this.workingHours[day] = {
        startTime: '09:00',
        endTime: '17:00',
        isClosed: false
      };

    });

  }

  // Load selected doctor's working hours
  onDoctorSelected(): void {

    if (this.selectedDoctorId === null) {
      return;
    }

    this.selectedDoctorId = Number(this.selectedDoctorId);

    this.confirmationMessage = '';

    this.initializeWorkingHours();

    this.workingHoursService
      .getWorkingHours(this.selectedDoctorId)
      .subscribe({

        next: (data: any[]) => {

          console.log('Working hours loaded:', data);

          data.forEach(wh => {

            const day = wh.dayOfWeek;

            if (!this.workingHours[day]) {
              return;
            }

            const isClosed =
              wh.startTime === 'CLOSED' ||
              wh.endTime === 'CLOSED';

            this.workingHours[day] = {

              startTime: isClosed ? '09:00' : wh.startTime,
              endTime: isClosed ? '17:00' : wh.endTime,
              isClosed: isClosed

            };

          });

        },

        error: (error) => {

          console.error('Error loading working hours:', error);

          this.confirmationMessage =
            'Unable to load working hours.';

        }

      });

  }

  // Mark a day as closed
  toggleDayAsClosed(day: string): void {

    this.workingHours[day].isClosed =
      !this.workingHours[day].isClosed;

  }

  // Save working hours
  saveWorkingHours(): void {

    if (this.selectedDoctorId === null) {

      alert('Please select a doctor first.');

      return;

    }

    this.isLoading = true;
    this.confirmationMessage = '';

    const requests = this.daysOfWeek.map(day => {

      const dayHours = this.workingHours[day];

      return this.workingHoursService.saveWorkingHours({

        doctorId: this.selectedDoctorId,

        dayOfWeek: day,

        startTime: dayHours.isClosed
          ? 'CLOSED'
          : dayHours.startTime,

        endTime: dayHours.isClosed
          ? 'CLOSED'
          : dayHours.endTime

      });

    });

    forkJoin(requests).subscribe({

      next: () => {

        this.confirmationMessage =
          'Working hours saved successfully!';

        this.isLoading = false;

      },

      error: (error) => {

        console.error('Error saving working hours:', error);

        this.confirmationMessage =
          'Error saving working hours. Please try again.';

        this.isLoading = false;

      }

    });

  }

}
