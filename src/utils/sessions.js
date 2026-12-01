import { SHOW_TIMES, halls, ROWS, SEATS_PER_ROW } from "../data/halls";
import { parseDate } from "./pricing";

export function toISODate(d) {
  const m = String(d.getMonth() + 1).padStart(2, "0");
  const day = String(d.getDate()).padStart(2, "0");
  return `${d.getFullYear()}-${m}-${day}`;
}

// Bugünden itibaren 7 gün: haftanın her günü bilet alınabilir
export function nextSevenDays(from = new Date()) {
  return Array.from({ length: 7 }, (_, i) => {
    const d = new Date(from.getFullYear(), from.getMonth(), from.getDate() + i);
    return toISODate(d);
  });
}

export function formatLongDate(dateStr) {
  return parseDate(dateStr).toLocaleDateString("tr-TR", { day: "numeric", month: "long" });
}

// Seansları filme ve tarihe göre üretir (arka uçta bu veri veritabanından gelecek)
export function sessionsFor(movieId, dateStr) {
  return SHOW_TIMES.map((time, i) => ({
    id: `${movieId}-${dateStr}-${time}`,
    movieId, date: dateStr, time,
    hall: halls[(movieId + i) % halls.length],
  }));
}

// Dolu koltukları deterministik biçimde üretir (örnek veri)
function hash(str) {
  let h = 2166136261;
  for (const ch of str) { h ^= ch.charCodeAt(0); h = Math.imul(h, 16777619); }
  return h >>> 0;
}

export function occupiedSeats(sessionId) {
  const taken = new Set();
  for (const row of ROWS) {
    for (let n = 1; n <= SEATS_PER_ROW; n++) {
      if (hash(`${sessionId}-${row}${n}`) % 100 < 22) taken.add(`${row}${n}`);
    }
  }
  return taken;
}
