// Fiyat kuralları
export const SERVICE_FEE = 15;           // bilet başına hizmet bedeli (TL)
export const PRICES = { tam: 390, ogrenci: 360, halk: 250 };
export const TICKET_LABELS = { tam: "Tam", ogrenci: "Öğrenci", halk: "Halk günü" };

const DAY_NAMES = ["Pazar", "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi"];

export function parseDate(dateStr) {
  return new Date(`${dateStr}T00:00:00`);
}

export function isWednesday(dateStr) {
  return parseDate(dateStr).getDay() === 3;
}

export function dayName(dateStr) {
  return DAY_NAMES[parseDate(dateStr).getDay()];
}

// Çarşamba halk günü: herkes 250 TL. Diğer günler: öğrenci 360 TL, tam 390 TL.
export function ticketPrice(dateStr, type) {
  if (isWednesday(dateStr)) return PRICES.halk;
  return type === "ogrenci" ? PRICES.ogrenci : PRICES.tam;
}

export function calcTotal(dateStr, ticketTypes) {
  const tickets = ticketTypes.reduce((sum, t) => sum + ticketPrice(dateStr, t), 0);
  const fee = ticketTypes.length * SERVICE_FEE;
  return { tickets, fee, total: tickets + fee };
}

export const formatTL = (n) =>
  new Intl.NumberFormat("tr-TR", { style: "currency", currency: "TRY", maximumFractionDigits: 0 }).format(n);
