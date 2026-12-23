import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Room, RoomFilter } from './room.model';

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
}
