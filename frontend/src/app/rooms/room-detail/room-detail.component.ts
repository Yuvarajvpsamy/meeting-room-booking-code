import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { RoomsService } from '../rooms.service';
import { AvailabilityResult, Room } from '../room.model';
import { BookingsService } from '../../bookings/bookings.service';
import { Booking, BookingConflict, BookingConflictError } from '../../bookings/booking.model';
import { formatBookingDate, formatBookingTimeRange } from '../../shared/datetime-format';

@Component({
  selector: 'app-room-detail',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './room-detail.component.html',
  styleUrl: './room-detail.component.scss',
})
export class RoomDetailComponent {
  private readonly roomsService = inject(RoomsService);
  private readonly bookingsService = inject(BookingsService);
  private readonly route = inject(ActivatedRoute);
  private readonly roomId: string | null;

  protected readonly room = signal<Room | null>(null);
  protected readonly loading = signal(true);
  protected readonly notFound = signal(false);

  protected readonly availabilityDate = signal('');
  protected readonly availabilityStartTime = signal('');
  protected readonly availabilityEndTime = signal('');
  protected readonly availabilityChecking = signal(false);
  protected readonly availabilityResult = signal<AvailabilityResult | null>(null);
  protected readonly availabilityError = signal<string | null>(null);

  protected readonly bookingRequesterName = signal('');
  protected readonly bookingRequesterEmail = signal('');
  protected readonly bookingPurpose = signal('');
  protected readonly bookingDate = signal('');
  protected readonly bookingStartTime = signal('');
  protected readonly bookingEndTime = signal('');
  protected readonly bookingSubmitting = signal(false);
  protected readonly bookingConfirmation = signal<Booking | null>(null);
  protected readonly bookingConflict = signal<BookingConflict | null>(null);
  protected readonly bookingError = signal<string | null>(null);

  constructor() {
    this.roomId = this.route.snapshot.paramMap.get('roomId');
    if (!this.roomId) {
      this.loading.set(false);
      this.notFound.set(true);
      return;
    }

    this.roomsService.getRoomDetail(this.roomId).subscribe({
      next: (room) => {
        this.room.set(room);
        this.loading.set(false);
      },
      error: () => {
        this.notFound.set(true);
        this.loading.set(false);
      },
    });
  }

  protected checkAvailability(): void {
    if (!this.roomId) {
      return;
    }

    this.availabilityChecking.set(true);
    this.availabilityResult.set(null);
    this.availabilityError.set(null);

    this.roomsService
      .checkAvailability(this.roomId, this.availabilityDate(), this.availabilityStartTime(), this.availabilityEndTime())
      .subscribe({
        next: (result) => {
          this.availabilityResult.set(result);
          this.availabilityChecking.set(false);
        },
        error: (err: Error) => {
          this.availabilityError.set(err.message);
          this.availabilityChecking.set(false);
        },
      });
  }

  protected submitBooking(): void {
    if (!this.roomId) {
      return;
    }

    this.bookingSubmitting.set(true);
    this.bookingConfirmation.set(null);
    this.bookingConflict.set(null);
    this.bookingError.set(null);

    this.bookingsService
      .createBooking({
        roomId: this.roomId,
        requesterName: this.bookingRequesterName(),
        requesterEmail: this.bookingRequesterEmail(),
        purpose: this.bookingPurpose(),
        date: this.bookingDate(),
        startTime: this.bookingStartTime(),
        endTime: this.bookingEndTime(),
      })
      .subscribe({
        next: (booking) => {
          this.bookingConfirmation.set(booking);
          this.bookingSubmitting.set(false);
        },
        error: (err: Error) => {
          if (err instanceof BookingConflictError) {
            this.bookingConflict.set(err.conflict);
          } else {
            this.bookingError.set(err.message);
          }
          this.bookingSubmitting.set(false);
        },
      });
  }

  /** Presentational only: maps a facility name to a leading icon for its chip. */
  protected facilityIcon(facility: string): string {
    const key = facility.toLowerCase();
    if (key.includes('video')) {
      return '🎥';
    }
    if (key.includes('whiteboard')) {
      return '📝';
    }
    if (key.includes('display')) {
      return '🖥️';
    }
    return '✨';
  }

  protected readonly formatBookingDate = formatBookingDate;
  protected readonly formatBookingTimeRange = formatBookingTimeRange;
}
