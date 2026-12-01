import { ROWS, SEATS_PER_ROW } from "../data/halls";

export default function SeatMap({ occupied, selected, onToggle, hallName }) {
  return (
    <section aria-label={`${hallName} koltuk haritası`}>
      <div className="screen-bar" aria-hidden="true">PERDE</div>
      <div className="seat-map" role="group" aria-label="Koltuklar">
        {ROWS.map((row) => (
          <div className="seat-row" key={row}>
            <span className="row-label" aria-hidden="true">{row}</span>
            {Array.from({ length: SEATS_PER_ROW }, (_, i) => {
              const id = `${row}${i + 1}`;
              const taken = occupied.has(id);
              const isSelected = selected.includes(id);
              return (
                <span key={id} style={{ display: "contents" }}>
                  {i === SEATS_PER_ROW / 2 && <span className="seat-gap" aria-hidden="true" />}
                  <button type="button" className="seat" disabled={taken} aria-pressed={isSelected}
                    aria-label={`Koltuk ${id}${taken ? ", dolu" : isSelected ? ", seçildi" : ", boş"}`}
                    onClick={() => onToggle(id)}>
                    {i + 1}
                  </button>
                </span>
              );
            })}
          </div>
        ))}
      </div>
      <ul className="legend" aria-label="Gösterim">
        <li><span className="seat" aria-hidden="true" /> Boş</li>
        <li><span className="seat" aria-hidden="true" style={{ background: "var(--accent)", borderColor: "var(--accent)" }} /> Seçili</li>
        <li><span className="seat" aria-hidden="true" style={{ background: "#cdbba3", borderColor: "#bba78c" }} /> Dolu</li>
      </ul>
    </section>
  );
}
