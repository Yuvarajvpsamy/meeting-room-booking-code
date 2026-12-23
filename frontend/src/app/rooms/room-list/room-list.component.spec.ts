import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { RoomListComponent } from './room-list.component';
import { Room } from '../room.model';

describe('RoomListComponent', () => {
  let httpMock: HttpTestingController;

  const allRooms: Room[] = [
    { roomId: 'R001', roomName: 'Orchid', location: 'Floor 1', capacity: 4, facilities: ['Whiteboard'] },
    { roomId: 'R003', roomName: 'Lavender', location: 'Floor 2', capacity: 8, facilities: ['Video Conferencing'] },
  ];

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [RoomListComponent],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('renders only the rooms returned for the current filters', async () => {
    const fixture = TestBed.createComponent(RoomListComponent);
    fixture.detectChanges();

    httpMock.expectOne((r) => r.url === '/api/rooms').flush(allRooms);
    fixture.detectChanges();
    await fixture.whenStable();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('Orchid');
    expect(text).toContain('Lavender');
  });

  it('shows an empty-state message when no rooms match', async () => {
    const fixture = TestBed.createComponent(RoomListComponent);
    fixture.detectChanges();

    httpMock.expectOne((r) => r.url === '/api/rooms').flush([]);
    fixture.detectChanges();
    await fixture.whenStable();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('No rooms match your filters.');
  });
});
