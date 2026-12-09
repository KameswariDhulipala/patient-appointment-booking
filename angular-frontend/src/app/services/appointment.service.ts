
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface AppointmentDto {
  id: number;
  patientName: string;
  patientEmail: string;
  appointmentDate: string;
  appointmentTime: string;
  status: string;
}

@Injectable({
  providedIn: 'root'
})
export class AppointmentService {

  private apiUrl = 'http://localhost:5246/api/appointments';
  private doctorApiUrl = 'http://localhost:5246/api/doctor';
  private slotApiUrl = 'http://localhost:5246/api/appointment-slots';

  constructor(private http: HttpClient) { }

  getMyAppointments(year?: number, month?: number): Observable<AppointmentDto[]> {

    let url = `${this.apiUrl}/my-appointments`;

    if (year && month) {
      url += `?year=${year}&month=${month}`;
    }

    const token = localStorage.getItem('token');

    console.log('Token available:', !!token);

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    console.log(
      'Authorization header created:',
      headers.has('Authorization')
    );

    return this.http.get<AppointmentDto[]>(url, { headers });
  }

  getDoctorAppointments(
    doctorId: number,
    year?: number,
    month?: number
  ): Observable<AppointmentDto[]> {

    let url = `${this.apiUrl}/doctor/${doctorId}`;

    if (year && month) {
      url += `?year=${year}&month=${month}`;
    }

    return this.http.get<AppointmentDto[]>(url);
  }

  // Get all doctors
  getDoctors(): Observable<any[]> {
    return this.http.get<any[]>(this.doctorApiUrl);
  }

  // Get available appointment slots
  getAvailableSlots(doctorId: number, date: string): Observable<any[]> {
    return this.http.get<any[]>(
      `${this.slotApiUrl}/doctor/${doctorId}/available?date=${date}`
    );
  }

  // Book an appointment
  bookAppointment(patientId: number, slotId: number): Observable<any> {

    const bookingData = {
      patientId: patientId,
      appointmentSlotId: slotId
    };

    return this.http.post<any>(this.apiUrl, bookingData);
  }

  // Get patient appointments
  getPatientAppointments(patientId: number): Observable<any[]> {

    const token = localStorage.getItem('token');

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    return this.http.get<any[]>(
      `${this.apiUrl}/patient/${patientId}`,
      { headers }
    );
  }

  // Cancel an appointment
  cancelAppointment(appointmentId: number): Observable<any> {

    const token = localStorage.getItem('token');

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    return this.http.delete<any>(
      `${this.apiUrl}/${appointmentId}/cancel`,
      { headers }
    );
  }

  // Confirm appointment (Doctor)
  confirmAppointment(appointmentId: number): Observable<any> {

    const token = localStorage.getItem('token');

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    return this.http.put<any>(
      `${this.apiUrl}/${appointmentId}/confirm`,
      {},
      { headers }
    );
  }

  // Reject appointment (Doctor)
  rejectAppointment(appointmentId: number): Observable<any> {

    const token = localStorage.getItem('token');

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    return this.http.put<any>(
      `${this.apiUrl}/${appointmentId}/reject`,
      {},
      { headers }
    );
  }

}
