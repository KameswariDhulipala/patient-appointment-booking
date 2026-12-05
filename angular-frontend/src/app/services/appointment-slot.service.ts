
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AppointmentSlotService {

  private apiUrl = 'http://localhost:5246/api/appointment-slots';

  constructor(private http: HttpClient) {}

  getAvailableSlots(doctorId: number, date: Date): Observable<any[]> {

    // Format the date using local date values to avoid timezone changes.
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');

    const dateString = `${year}-${month}-${day}`;

    const url =
      `${this.apiUrl}/doctor/${doctorId}/available?date=${dateString}`;

    return this.http.get<any[]>(url);
  }
}
