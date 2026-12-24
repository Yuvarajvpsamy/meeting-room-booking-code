import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { BookingsService } from '../bookings.service';
import { BookingSummary } from '../booking.model';
import { formatBookingDate, formatBookingTimeRange } from '../../shared/datetime-format';

@Component({
  selector: 'app-my-bookings',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './my-bookings.component.html',
  styleUrl: './my-bookings.component.scss',
})
export class MyBookingsComponent {
  private readonly bookingsService = inject(BookingsService);

  protected readonly email = signal('');
  protected readonly loading = signal(false);
  protected readonly loaded = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly bookings = signal<BookingSummary[]>([]);

  protected readonly pendingCancelId = signal<number | null>(null);
  protected readonly cancelError = signal<string | null>(null);

  protected loadBookings(): void {
    this.loading.set(true);
    this.error.set(null);
    this.cancelError.set(null);
    this.pendingCancelId.set(null);

    this.bookingsService.getBookings(this.email()).subscribe({
      next: (bookings) => {
        this.bookings.set(bookings);
        this.loaded.set(true);
        this.loading.set(false);
      },
      error: (err: Error) => {
        this.error.set(err.message);
        this.loading.set(false);
      },
    });
  }

  protected requestCancel(id: number): void {
    this.cancelError.set(null);
    this.pendingCancelId.set(id);
  }

  protected cancelCancel(): void {
    this.pendingCancelId.set(null);
  }

  protected confirmCancel(id: number): void {
    this.bookingsService.cancelBooking(id, this.email()).subscribe({
      next: () => {
        this.bookings.update((list) => list.filter((b) => b.id !== id));
        this.pendingCancelId.set(null);
      },
      error: (err: Error) => {
        this.cancelError.set(err.message);
        this.pendingCancelId.set(null);
      },
    });
  }

  protected readonly formatBookingDate = formatBookingDate;
  protected readonly formatBookingTimeRange = formatBookingTimeRange;
}
