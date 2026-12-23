import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, catchError, throwError } from 'rxjs';
import {
  Booking,
  BookingConflict,
  BookingConflictError,
  BookingSummary,
  CreateBookingRequest,
} from './booking.model';

@Injectable({ providedIn: 'root' })
export class BookingsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/bookings';

  createBooking(request: CreateBookingRequest): Observable<Booking> {
    return this.http.post<Booking>(this.baseUrl, request).pipe(
      catchError((err: HttpErrorResponse) => {
        if (err.status === 409) {
          return throwError(() => new BookingConflictError(err.error as BookingConflict));
        }
        const message = typeof err.error === 'string' ? err.error : 'Unable to create booking.';
        return throwError(() => new Error(message));
      }),
    );
  }

  getBookings(requesterEmail: string): Observable<BookingSummary[]> {
    const params = new HttpParams().set('requesterEmail', requesterEmail);
    return this.http.get<BookingSummary[]>(this.baseUrl, { params }).pipe(
      catchError((err: HttpErrorResponse) => {
        const message = typeof err.error === 'string' ? err.error : 'Unable to load bookings.';
        return throwError(() => new Error(message));
      }),
    );
  }

  cancelBooking(id: number, requesterEmail: string): Observable<void> {
    const params = new HttpParams().set('requesterEmail', requesterEmail);
    return this.http.delete<void>(`${this.baseUrl}/${id}`, { params }).pipe(
      catchError(() => throwError(() => new Error('Unable to cancel that booking.'))),
    );
  }
}
