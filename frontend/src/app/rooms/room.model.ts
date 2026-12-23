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
