import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { RoomDetailComponent } from './room-detail.component';
import { Room } from '../room.model';

describe('RoomDetailComponent', () => {
  let httpMock: HttpTestingController;

  const orchid: Room = {
    roomId: 'R001',
    roomName: 'Orchid',
    location: 'Floor 1',
    capacity: 4,
    facilities: ['Whiteboard'],
  };

  function createWithRoomId(roomId: string) {
    TestBed.configureTestingModule({
      imports: [RoomDetailComponent],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
        {
          provide: ActivatedRoute,
          useValue: { snapshot: { paramMap: convertToParamMap({ roomId }) } },
        },
      ],
    });
    httpMock = TestBed.inject(HttpTestingController);
    return TestBed.createComponent(RoomDetailComponent);
  }

  afterEach(() => {
    httpMock.verify();
  });

  it('renders the room detail fields when the room exists', async () => {
    const fixture = createWithRoomId('R001');
    fixture.detectChanges();

    httpMock.expectOne('/api/rooms/R001').flush(orchid);
    fixture.detectChanges();
    await fixture.whenStable();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('Orchid');
    expect(text).toContain('Floor 1');
    expect(text).toContain('Whiteboard');
  });

  it('shows a user-facing not-found message with no internal error detail when the room does not exist', async () => {
    const fixture = createWithRoomId('R999');
    fixture.detectChanges();

    httpMock.expectOne('/api/rooms/R999').flush('Not Found', { status: 404, statusText: 'Not Found' });
    fixture.detectChanges();
    await fixture.whenStable();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain("couldn't find that room");
    expect(text).not.toContain('404');
    expect(text).not.toContain('HttpErrorResponse');
  });
});
