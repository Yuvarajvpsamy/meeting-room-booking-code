export interface CreateBookingRequest {
  roomId: string;
  requesterName: string;
  requesterEmail: string;
  purpose: string;
  date: string;
  startTime: string;
  endTime: string;
}

export interface Booking {
  id: number;
  roomId: string;
  requesterName: string;
  requesterEmail: string;
  purpose: string;
  startTime: string;
  endTime: string;
}

export interface BookingConflict {
  startTime: string;
  endTime: string;
}

export interface BookingSummary {
  id: number;
  roomId: string;
  roomName: string;
  location: string;
  startTime: string;
  endTime: string;
  purpose: string;
}

export class BookingConflictError extends Error {
  constructor(public readonly conflict: BookingConflict) {
    super('This room is already booked for part of the requested window.');
  }
}
