import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { MyBookingsComponent } from './my-bookings.component';
import { BookingSummary } from '../booking.model';

describe('MyBookingsComponent', () => {
  let httpMock: HttpTestingController;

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

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [MyBookingsComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  function setEmailAndLoad(fixture: ReturnType<typeof TestBed.createComponent<MyBookingsComponent>>) {
    const component = fixture.componentInstance as unknown as {
      email: { set: (v: string) => void };
      loadBookings: () => void;
    };
    component.email.set('jane@example.com');
    component.loadBookings();
  }

  it('renders the bookings returned for the entered email', async () => {
    const fixture = TestBed.createComponent(MyBookingsComponent);
    fixture.detectChanges();

    setEmailAndLoad(fixture);
    httpMock.expectOne((r) => r.url === '/api/bookings').flush(summaries);
    fixture.detectChanges();
    await fixture.whenStable();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('Orchid');
    expect(text).toContain('Team sync');
  });

  it('shows an empty-state message when the email has no bookings', async () => {
    const fixture = TestBed.createComponent(MyBookingsComponent);
    fixture.detectChanges();

    setEmailAndLoad(fixture);
    httpMock.expectOne((r) => r.url === '/api/bookings').flush([]);
    fixture.detectChanges();
    await fixture.whenStable();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('You have no bookings.');
  });

  it('removes a booking from the list after a successful cancellation', async () => {
    const fixture = TestBed.createComponent(MyBookingsComponent);
    fixture.detectChanges();

    setEmailAndLoad(fixture);
    httpMock.expectOne((r) => r.url === '/api/bookings').flush(summaries);
    fixture.detectChanges();
    await fixture.whenStable();

    const component = fixture.componentInstance as unknown as {
      requestCancel: (id: number) => void;
      confirmCancel: (id: number) => void;
    };
    component.requestCancel(1);
    fixture.detectChanges();
    await fixture.whenStable();

    let text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('Cancel this booking?');

    component.confirmCancel(1);
    httpMock.expectOne((r) => r.url === '/api/bookings/1').flush(null, { status: 204, statusText: 'No Content' });
    fixture.detectChanges();
    await fixture.whenStable();

    text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).not.toContain('Orchid');
    expect(text).toContain('You have no bookings.');
  });
});
