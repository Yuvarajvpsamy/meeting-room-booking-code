import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { RoomsService } from '../rooms.service';
import { AvailabilityResult, Room } from '../room.model';

@Component({
  selector: 'app-room-detail',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './room-detail.component.html',
  styleUrl: './room-detail.component.scss',
})
export class RoomDetailComponent {
  private readonly roomsService = inject(RoomsService);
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
}
