import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { BookingsService } from './bookings.service';
import { Booking, BookingConflictError, BookingSummary, CreateBookingRequest } from './booking.model';

describe('BookingsService', () => {
  let service: BookingsService;
  let httpMock: HttpTestingController;

  const validRequest: CreateBookingRequest = {
    roomId: 'R001',
    requesterName: 'Jane Doe',
    requesterEmail: 'jane@example.com',
    purpose: 'Team sync',
    date: '2026-01-10',
    startTime: '09:00',
    endTime: '10:00',
  };

  const createdBooking: Booking = {
    id: 1,
    roomId: 'R001',
    requesterName: 'Jane Doe',
    requesterEmail: 'jane@example.com',
    purpose: 'Team sync',
    startTime: '2026-01-10T09:00:00',
    endTime: '2026-01-10T10:00:00',
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(BookingsService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('posts the booking request and returns the created booking', () => {
    service.createBooking(validRequest).subscribe((booking) => {
      expect(booking).toEqual(createdBooking);
    });

    const req = httpMock.expectOne('/api/bookings');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(validRequest);
    req.flush(createdBooking, { status: 201, statusText: 'Created' });
  });

  it('surfaces a 409 response as a BookingConflictError with the conflicting time range', () => {
    let caught: unknown;
    service.createBooking(validRequest).subscribe({ error: (err) => (caught = err) });

    const req = httpMock.expectOne('/api/bookings');
    req.flush(
      { startTime: '2026-01-10T09:00:00', endTime: '2026-01-10T10:00:00' },
      { status: 409, statusText: 'Conflict' },
    );

    expect(caught).toBeInstanceOf(BookingConflictError);
    expect((caught as BookingConflictError).conflict.startTime).toBe('2026-01-10T09:00:00');
  });

  it('surfaces a 400 response as a plain Error with the validation message', () => {
    let caught: Error | undefined;
    service.createBooking(validRequest).subscribe({ error: (err) => (caught = err) });

    const req = httpMock.expectOne('/api/bookings');
    req.flush('Requester email is not a valid email address.', { status: 400, statusText: 'Bad Request' });

    expect(caught?.message).toContain('email');
  });

  it('requests bookings for the given email', () => {
    const summaries: BookingSummary[] = [
      {
        id: 1,
        roomId: 'R001',
        roomName: 'Orchid',
        location: 'Floor 1',
        startTime: '2026-01-10T09:00:00',
        endTime: '2026-01-10T10:00:00',
        purpose: 'Team sync',
      },
    ];

    service.getBookings('jane@example.com').subscribe((bookings) => {
      expect(bookings).toEqual(summaries);
    });

    const req = httpMock.expectOne((r) => r.url === '/api/bookings');
    expect(req.request.params.get('requesterEmail')).toBe('jane@example.com');
    req.flush(summaries);
  });

  it('cancels a booking for the given id and email', () => {
    let completed = false;
    service.cancelBooking(1, 'jane@example.com').subscribe(() => (completed = true));

    const req = httpMock.expectOne((r) => r.url === '/api/bookings/1');
    expect(req.request.method).toBe('DELETE');
    expect(req.request.params.get('requesterEmail')).toBe('jane@example.com');
    req.flush(null, { status: 204, statusText: 'No Content' });

    expect(completed).toBe(true);
  });

  it('surfaces a rejected cancellation as a plain Error', () => {
    let caught: Error | undefined;
    service.cancelBooking(1, 'someone-else@example.com').subscribe({ error: (err) => (caught = err) });

    const req = httpMock.expectOne((r) => r.url === '/api/bookings/1');
    req.flush('Not Found', { status: 404, statusText: 'Not Found' });

    expect(caught?.message).toContain('Unable to cancel');
  });
});
