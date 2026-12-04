
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { DoctorService } from '../../services/doctor.services';

@Component({
  selector: 'app-doctor-profile-setup',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './doctor-profile-setup.component.html'
})
export class DoctorProfileSetupComponent {

  constructor(private doctorService: DoctorService) {}

  doctor = {
    name: '',
    email: '',
    password: '',
    qualifications: '',
    specialty: '',
    bio: ''
  };

  submitted = false;
  errorMessage = '';
  successMessage = '';

  onSubmit() {

    this.submitted = true;

    // Validate required fields
    if (
      !this.doctor.name.trim() ||
      !this.doctor.email.trim() ||
      !this.doctor.password ||
      !this.doctor.specialty.trim()
    ) {
      this.errorMessage = 'Please fill in all required fields.';
      this.successMessage = '';
      return;
    }

    // Clear previous messages
    this.errorMessage = '';
    this.successMessage = '';

    // Send doctor details to .NET backend
    this.doctorService.createDoctor(this.doctor).subscribe({

      next: (response: any) => {

        console.log('SUCCESS RESPONSE:', response);

        this.successMessage =
          response.message || 'Doctor profile saved successfully!';

        this.errorMessage = '';

        // Reset form after successful registration
        this.doctor = {
          name: '',
          email: '',
          password: '',
          qualifications: '',
          specialty: '',
          bio: ''
        };

        this.submitted = false;
      },

      error: (error: HttpErrorResponse) => {

        this.successMessage = '';

        // Print complete backend response
        console.log(
          'BACKEND ERROR:',
          JSON.stringify(error.error, null, 2)
        );

        console.log('HTTP STATUS:', error.status);

        // Display actual error message
        if (error.error?.message) {
          this.errorMessage = error.error.message;
        }
        else if (error.error?.errors) {
          this.errorMessage = JSON.stringify(error.error.errors);
        }
        else {
          this.errorMessage =
            'Registration failed. Check browser console and Network Response.';
        }

        console.error('FULL ERROR:', error);
      }

    });
  }
}
