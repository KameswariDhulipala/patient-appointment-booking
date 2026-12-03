import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  email = '';
  password = '';
  message = '';

  constructor(private http: HttpClient) {}

  login() {
    const loginData = {
      email: this.email,
      password: this.password
    };

    this.http.post(
      'https://localhost:5246/api/Auth/login',
      loginData
    ).subscribe({
      next: (response: any) => {
        this.message = response.message || 'Login successful!';
      },
      error: (error) => {
        this.message =
          error.error?.message || 'Login failed. Please check your details.';
      }
    });
  }
}