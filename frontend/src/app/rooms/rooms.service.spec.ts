import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { RoomsService } from './rooms.service';
import { Room } from './room.model';

describe('RoomsService', () => {
  let service: RoomsService;
  let httpMock: HttpTestingController;

  const sampleRooms: Room[] = [
    { roomId: 'R001', roomName: 'Orchid', location: 'Floor 1', capacity: 4, facilities: ['Whiteboard'] },
  ];

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(RoomsService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('requests the room list with no params when no filter is given', () => {
    service.getRooms().subscribe((rooms) => {
      expect(rooms).toEqual(sampleRooms);
    });

    const req = httpMock.expectOne((r) => r.url === '/api/rooms');
    expect(req.request.params.keys().length).toBe(0);
    req.flush(sampleRooms);
  });

  it('sends location and minCapacity as query params when filtering', () => {
    service.getRooms({ location: 'Floor 1', minCapacity: 8 }).subscribe();

    const req = httpMock.expectOne((r) => r.url === '/api/rooms');
    expect(req.request.params.get('location')).toBe('Floor 1');
    expect(req.request.params.get('minCapacity')).toBe('8');
    req.flush(sampleRooms);
  });

  it('requests a single room by id for detail', () => {
    service.getRoomDetail('R001').subscribe((room) => {
      expect(room).toEqual(sampleRooms[0]);
    });

    const req = httpMock.expectOne('/api/rooms/R001');
    req.flush(sampleRooms[0]);
  });

  it('sends date, startTime and endTime as query params when checking availability', () => {
    service.checkAvailability('R001', '2026-01-10', '09:00', '10:00').subscribe((result) => {
      expect(result.isAvailable).toBe(true);
    });

    const req = httpMock.expectOne((r) => r.url === '/api/rooms/R001/availability');
    expect(req.request.params.get('date')).toBe('2026-01-10');
    expect(req.request.params.get('startTime')).toBe('09:00');
    expect(req.request.params.get('endTime')).toBe('10:00');
    req.flush({ isAvailable: true, conflict: null });
  });

  it('surfaces the backend validation message on a 400 response', () => {
    let caught: Error | undefined;
    service.checkAvailability('R001', '2026-01-10', '06:00', '07:00').subscribe({
      error: (err) => (caught = err),
    });

    const req = httpMock.expectOne((r) => r.url === '/api/rooms/R001/availability');
    req.flush('Requested time must be within working hours (08:00–20:00).', { status: 400, statusText: 'Bad Request' });

    expect(caught?.message).toContain('working hours');
  });
});
