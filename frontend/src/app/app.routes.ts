import { Routes } from '@angular/router';
import { RoomListComponent } from './rooms/room-list/room-list.component';
import { RoomDetailComponent } from './rooms/room-detail/room-detail.component';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'rooms' },
  { path: 'rooms', component: RoomListComponent },
  { path: 'rooms/:roomId', component: RoomDetailComponent },
];
