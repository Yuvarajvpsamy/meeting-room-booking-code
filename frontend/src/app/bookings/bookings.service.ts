import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, catchError, throwError } from 'rxjs';
import { Booking, BookingConflict, BookingConflictError, CreateBookingRequest } from './booking.model';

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
}
