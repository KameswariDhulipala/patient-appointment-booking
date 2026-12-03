import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class DoctorScheduleService {

  private apiUrl = 'http://localhost:5246/api';

  constructor(private http: HttpClient) {}

  // Get JWT token and send it to ASP.NET
  private getHeaders(): HttpHeaders {
    const token = localStorage.getItem('token');

    return new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
  }

  // Get doctor's appointments
  getDoctorAppointments(doctorId: number): Observable<any> {
    return this.http.get(
      `${this.apiUrl}/appointments/doctor/${doctorId}`,
      { headers: this.getHeaders() }
    );
  }

  // Get doctor's appointment slots
  getDoctorSlots(doctorId: number): Observable<any> {
    return this.http.get(
      `${this.apiUrl}/appointment-slots/doctor/${doctorId}`,
      { headers: this.getHeaders() }
    );
  }
}