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

  it('shows an available message when the checked window is free', async () => {
    const fixture = createWithRoomId('R001');
    fixture.detectChanges();
    httpMock.expectOne('/api/rooms/R001').flush(orchid);
    fixture.detectChanges();
    await fixture.whenStable();

    const component = fixture.componentInstance as unknown as {
      availabilityDate: { set: (v: string) => void };
      availabilityStartTime: { set: (v: string) => void };
      availabilityEndTime: { set: (v: string) => void };
      checkAvailability: () => void;
    };
    component.availabilityDate.set('2026-01-10');
    component.availabilityStartTime.set('09:00');
    component.availabilityEndTime.set('10:00');
    component.checkAvailability();

    httpMock.expectOne((r) => r.url === '/api/rooms/R001/availability').flush({ isAvailable: true, conflict: null });
    fixture.detectChanges();
    await fixture.whenStable();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('available for the selected time');
  });

  it('shows the conflicting time range when the checked window is unavailable', async () => {
    const fixture = createWithRoomId('R001');
    fixture.detectChanges();
    httpMock.expectOne('/api/rooms/R001').flush(orchid);
    fixture.detectChanges();
    await fixture.whenStable();

    const component = fixture.componentInstance as unknown as {
      availabilityDate: { set: (v: string) => void };
      availabilityStartTime: { set: (v: string) => void };
      availabilityEndTime: { set: (v: string) => void };
      checkAvailability: () => void;
    };
    component.availabilityDate.set('2026-01-10');
    component.availabilityStartTime.set('09:30');
    component.availabilityEndTime.set('10:30');
    component.checkAvailability();

    httpMock.expectOne((r) => r.url === '/api/rooms/R001/availability').flush({
      isAvailable: false,
      conflict: { startTime: '2026-01-10T09:00:00', endTime: '2026-01-10T10:00:00' },
    });
    fixture.detectChanges();
    await fixture.whenStable();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('Not available');
    expect(text).toContain('2026-01-10T09:00:00');
  });

  it('surfaces the backend validation message as a user-facing error', async () => {
    const fixture = createWithRoomId('R001');
    fixture.detectChanges();
    httpMock.expectOne('/api/rooms/R001').flush(orchid);
    fixture.detectChanges();
    await fixture.whenStable();

    const component = fixture.componentInstance as unknown as {
      availabilityDate: { set: (v: string) => void };
      availabilityStartTime: { set: (v: string) => void };
      availabilityEndTime: { set: (v: string) => void };
      checkAvailability: () => void;
    };
    component.availabilityDate.set('2026-01-10');
    component.availabilityStartTime.set('06:00');
    component.availabilityEndTime.set('07:00');
    component.checkAvailability();

    httpMock
      .expectOne((r) => r.url === '/api/rooms/R001/availability')
      .flush('Requested time must be within working hours (08:00–20:00).', { status: 400, statusText: 'Bad Request' });
    fixture.detectChanges();
    await fixture.whenStable();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('working hours');
  });

  function setBookingFields(fixture: ReturnType<typeof createWithRoomId>) {
    const component = fixture.componentInstance as unknown as {
      bookingRequesterName: { set: (v: string) => void };
      bookingRequesterEmail: { set: (v: string) => void };
      bookingPurpose: { set: (v: string) => void };
      bookingDate: { set: (v: string) => void };
      bookingStartTime: { set: (v: string) => void };
      bookingEndTime: { set: (v: string) => void };
      submitBooking: () => void;
    };
    component.bookingRequesterName.set('Jane Doe');
    component.bookingRequesterEmail.set('jane@example.com');
    component.bookingPurpose.set('Team sync');
    component.bookingDate.set('2026-01-10');
    component.bookingStartTime.set('09:00');
    component.bookingEndTime.set('10:00');
    return component;
  }

  it('shows a confirmation when the booking is created successfully', async () => {
    const fixture = createWithRoomId('R001');
    fixture.detectChanges();
    httpMock.expectOne('/api/rooms/R001').flush(orchid);
    fixture.detectChanges();
    await fixture.whenStable();

    const component = setBookingFields(fixture);
    component.submitBooking();

    httpMock.expectOne('/api/bookings').flush({
      id: 1,
      roomId: 'R001',
      requesterName: 'Jane Doe',
      requesterEmail: 'jane@example.com',
      purpose: 'Team sync',
      startTime: '2026-01-10T09:00:00',
      endTime: '2026-01-10T10:00:00',
    });
    fixture.detectChanges();
    await fixture.whenStable();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('Booked!');
    expect(text).toContain('Team sync');
  });

  it('shows the conflicting time range as a user-facing message on a 409 response', async () => {
    const fixture = createWithRoomId('R001');
    fixture.detectChanges();
    httpMock.expectOne('/api/rooms/R001').flush(orchid);
    fixture.detectChanges();
    await fixture.whenStable();

    const component = setBookingFields(fixture);
    component.submitBooking();

    httpMock
      .expectOne('/api/bookings')
      .flush({ startTime: '2026-01-10T09:00:00', endTime: '2026-01-10T10:00:00' }, { status: 409, statusText: 'Conflict' });
    fixture.detectChanges();
    await fixture.whenStable();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('already booked');
    expect(text).toContain('2026-01-10T09:00:00');
  });

  it('shows a validation message as a user-facing error on a 400 response', async () => {
    const fixture = createWithRoomId('R001');
    fixture.detectChanges();
    httpMock.expectOne('/api/rooms/R001').flush(orchid);
    fixture.detectChanges();
    await fixture.whenStable();

    const component = setBookingFields(fixture);
    component.submitBooking();

    httpMock
      .expectOne('/api/bookings')
      .flush('Requester email is not a valid email address.', { status: 400, statusText: 'Bad Request' });
    fixture.detectChanges();
    await fixture.whenStable();

    const errorEl = (fixture.nativeElement as HTMLElement).querySelector('.booking-error');
    expect(errorEl?.textContent).toContain('Requester email is not a valid email address.');
  });
});
