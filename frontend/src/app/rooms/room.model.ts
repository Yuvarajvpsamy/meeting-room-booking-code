export interface Room {
  roomId: string;
  roomName: string;
  location: string;
  capacity: number;
  facilities: string[];
}

export interface RoomFilter {
  location?: string;
  minCapacity?: number;
}

export interface AvailabilityConflict {
  startTime: string;
  endTime: string;
}

export interface AvailabilityResult {
  isAvailable: boolean;
  conflict: AvailabilityConflict | null;
}
