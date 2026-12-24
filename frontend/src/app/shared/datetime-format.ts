/**
 * The API returns booking start/end times as offset-less ISO datetime strings
 * (e.g. "2026-12-28T10:00:00"), which `new Date(...)` parses as local wall-clock
 * time — exactly the room's local time, no timezone conversion. These helpers
 * turn that into display text instead of showing the raw ISO string.
 */

const dateFormatter = new Intl.DateTimeFormat(undefined, {
  weekday: 'short',
  day: 'numeric',
  month: 'short',
  year: 'numeric',
});

const timeFormatter = new Intl.DateTimeFormat(undefined, {
  hour: 'numeric',
  minute: '2-digit',
});

export function formatBookingDate(iso: string): string {
  return dateFormatter.format(new Date(iso));
}

export function formatBookingTime(iso: string): string {
  return timeFormatter.format(new Date(iso));
}

export function formatBookingTimeRange(startIso: string, endIso: string): string {
  return `${formatBookingTime(startIso)} – ${formatBookingTime(endIso)}`;
}
