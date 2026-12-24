import { Component, inject, signal } from '@angular/core';
import { NgClass } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { RoomsService } from '../rooms.service';
import { Room } from '../room.model';

@Component({
  selector: 'app-room-list',
  standalone: true,
  imports: [FormsModule, RouterLink, NgClass],
  templateUrl: './room-list.component.html',
  styleUrl: './room-list.component.scss',
})
export class RoomListComponent {
  private readonly roomsService = inject(RoomsService);

  protected readonly locationFilter = signal('');
  protected readonly minCapacityFilter = signal<number | null>(null);
  protected readonly rooms = signal<Room[]>([]);
  protected readonly loading = signal(false);
  protected readonly hasSearched = signal(false);

  constructor() {
    this.applyFilters();
  }

  protected applyFilters(): void {
    this.loading.set(true);
    this.roomsService
      .getRooms({
        location: this.locationFilter() || undefined,
        minCapacity: this.minCapacityFilter() ?? undefined,
      })
      .subscribe((rooms) => {
        this.rooms.set(rooms);
        this.loading.set(false);
        this.hasSearched.set(true);
      });
  }

  /** Presentational only: cycles a gradient "photo" banner per card since rooms have no image. */
  protected photoBannerClass(index: number): string {
    return `photo-banner--${(index % 5) + 1}`;
  }

  /** Presentational only: a representative icon per room, cycled for visual variety. */
  protected roomIcon(index: number): string {
    const icons = ['🏢', '🌿', '💡', '🧩', '🌤️'];
    return icons[index % icons.length];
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
}
