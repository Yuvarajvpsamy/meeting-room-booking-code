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
});
