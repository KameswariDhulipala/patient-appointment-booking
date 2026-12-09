
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-notification-settings',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './notification-settings.component.html'
})
export class NotificationSettingsComponent implements OnInit {

  private apiUrl = 'http://localhost:5246/api/appointments';

  reminderSettings = {
    smsReminderEnabled: false,
    phoneNumber: ''
  };

  isSaving = false;
  successMessage = '';
  errorMessage = '';

  constructor(
    private http: HttpClient,
    private authService: AuthService
  ) {}

  // LOAD SAVED SETTINGS WHEN PAGE OPENS
  ngOnInit() {
    this.loadSettings();
  }

  loadSettings() {

    const patientId = this.authService.getCurrentPatientId();
    const token = this.authService.getToken();

    if (!patientId || !token) {
      this.errorMessage = 'Please log in as a patient first.';
      return;
    }

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    this.http.get<any>(
      `${this.apiUrl}/${patientId}/reminder-preferences`,
      { headers }
    ).subscribe({
      next: (response) => {

        this.reminderSettings.smsReminderEnabled =
          response.smsReminderEnabled;

        this.reminderSettings.phoneNumber =
          response.phoneNumber || '';
      },
      error: (error) => {

        this.errorMessage =
          error.error?.message ||
          'Unable to load notification settings.';
      }
    });
  }

  onReminderToggle() {
    this.successMessage = '';
    this.errorMessage = '';
  }

  // SAVE NOTIFICATION SETTINGS
  saveSettings() {

    const patientId = this.authService.getCurrentPatientId();
    const token = this.authService.getToken();

    if (!patientId || !token) {
      this.errorMessage = 'Please log in as a patient first.';
      return;
    }

    if (
      this.reminderSettings.smsReminderEnabled &&
      !this.reminderSettings.phoneNumber.trim()
    ) {
      this.errorMessage = 'Please enter your phone number.';
      return;
    }

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    const requestBody = {
      SmsReminderEnabled: this.reminderSettings.smsReminderEnabled,
      PhoneNumber: this.reminderSettings.phoneNumber.trim()
    };

    this.isSaving = true;
    this.successMessage = '';
    this.errorMessage = '';

    this.http.post(
      `${this.apiUrl}/${patientId}/reminder-preferences`,
      requestBody,
      { headers }
    ).subscribe({
      next: () => {
        this.isSaving = false;
        this.successMessage = 'Notification settings saved successfully!';
      },
      error: (error) => {
        this.isSaving = false;

        this.errorMessage =
          error.error?.message ||
          error.error?.error ||
          'Unable to save notification settings. Please try again.';
      }
    });
  }

  // RESET THE FORM
  cancelChanges() {

    this.loadSettings();

    this.successMessage = '';
    this.errorMessage = '';
  }
}
