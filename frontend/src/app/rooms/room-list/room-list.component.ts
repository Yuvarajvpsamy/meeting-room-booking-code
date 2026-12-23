import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { RoomsService } from '../rooms.service';
import { Room } from '../room.model';

@Component({
  selector: 'app-room-list',
  standalone: true,
  imports: [FormsModule, RouterLink],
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
}
