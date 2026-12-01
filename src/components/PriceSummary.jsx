import { TICKET_LABELS, calcTotal, formatTL, isWednesday, ticketPrice, SERVICE_FEE } from "../utils/pricing";

export default function PriceSummary({ date, seats, types, onTypeChange, onConfirm, disabled }) {
  const wednesday = isWednesday(date);
  const ticketTypes = seats.map((s) => types[s] ?? "tam");
  const { tickets, fee, total } = calcTotal(date, ticketTypes);

  return (
    <aside className="panel summary" aria-labelledby="ozet-baslik">
      <h3 id="ozet-baslik">Sipariş özeti</h3>
      {wednesday && (
        <p className="promo"><strong>Çarşamba halk günü!</strong> Tüm biletler {formatTL(ticketPrice(date, "tam"))}.</p>
      )}
      {seats.length === 0 ? (
        <p className="muted">Henüz koltuk seçmedin. Haritadan bir veya daha fazla koltuk seç.</p>
      ) : (
        <>
          <ul className="summary-list">
            {seats.map((seat) => (
              <li key={seat}>
                <span>Koltuk <strong>{seat}</strong></span>
                {wednesday ? (
                  <span>{TICKET_LABELS.halk}</span>
                ) : (
                  <>
                    <label className="visually-hidden" htmlFor={`tip-${seat}`}>{seat} bilet türü</label>
                    <select id={`tip-${seat}`} value={types[seat] ?? "tam"} onChange={(e) => onTypeChange(seat, e.target.value)}>
                      <option value="tam">Tam – {formatTL(ticketPrice(date, "tam"))}</option>
                      <option value="ogrenci">Öğrenci – {formatTL(ticketPrice(date, "ogrenci"))}</option>
                    </select>
                  </>
                )}
              </li>
            ))}
          </ul>
          <table className="price-table">
            <caption className="visually-hidden">Fiyat dökümü</caption>
            <tbody>
              <tr><th scope="row">Bilet ({seats.length})</th><td>{formatTL(tickets)}</td></tr>
              <tr><th scope="row">Hizmet bedeli ({seats.length} × {formatTL(SERVICE_FEE)})</th><td>{formatTL(fee)}</td></tr>
            </tbody>
            <tfoot>
              <tr><th scope="row">Toplam</th><td>{formatTL(total)}</td></tr>
            </tfoot>
          </table>
        </>
      )}
      <button className="btn btn--block" type="button" onClick={onConfirm} disabled={disabled || seats.length === 0}>
        Rezervasyonu tamamla
      </button>
    </aside>
  );
}
