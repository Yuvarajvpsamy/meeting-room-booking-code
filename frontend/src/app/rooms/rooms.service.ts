import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, catchError, throwError } from 'rxjs';
import { AvailabilityResult, Room, RoomFilter } from './room.model';

@Injectable({ providedIn: 'root' })
export class RoomsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/rooms';

  getRooms(filter: RoomFilter = {}): Observable<Room[]> {
    let params = new HttpParams();
    if (filter.location) {
      params = params.set('location', filter.location);
    }
    if (filter.minCapacity != null) {
      params = params.set('minCapacity', filter.minCapacity);
    }
    return this.http.get<Room[]>(this.baseUrl, { params });
  }

  getRoomDetail(roomId: string): Observable<Room> {
    return this.http.get<Room>(`${this.baseUrl}/${roomId}`);
  }

  checkAvailability(roomId: string, date: string, startTime: string, endTime: string): Observable<AvailabilityResult> {
    const params = new HttpParams().set('date', date).set('startTime', startTime).set('endTime', endTime);
    return this.http.get<AvailabilityResult>(`${this.baseUrl}/${roomId}/availability`, { params }).pipe(
      catchError((err: HttpErrorResponse) => {
        const message = typeof err.error === 'string' ? err.error : 'Unable to check availability.';
        return throwError(() => new Error(message));
      }),
    );
  }
}
