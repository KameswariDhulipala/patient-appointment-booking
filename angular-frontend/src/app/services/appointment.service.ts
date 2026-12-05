
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AppointmentService {

  private apiUrl = 'http://localhost:5246/api/appointments';
  private doctorApiUrl = 'http://localhost:5246/api/doctor';
  private slotApiUrl = 'http://localhost:5246/api/appointment-slots';

  constructor(private http: HttpClient) {}

  // Get all doctors
  getDoctors(): Observable<any[]> {
    return this.http.get<any[]>(this.doctorApiUrl);
  }

  // Get available slots
  getAvailableSlots(
    doctorId: number,
    date: string
  ): Observable<any[]> {

    return this.http.get<any[]>(
      `${this.slotApiUrl}/doctor/${doctorId}/available?date=${date}`
    );
  }

  // Book appointment
  bookAppointment(
    patientId: number,
    slotId: number
  ): Observable<any> {

    const bookingData = {
      patientId: patientId,
      slotId: slotId
    };

    return this.http.post<any>(this.apiUrl, bookingData);
  }
}
