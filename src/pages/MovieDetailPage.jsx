import { useMemo, useState } from "react";
import { Link, useNavigate, useParams } from "react-router-dom";
import { useApp } from "../context/AppContext";
import SeatMap from "../components/SeatMap";
import PriceSummary from "../components/PriceSummary";
import { dayName, isWednesday, calcTotal, formatTL } from "../utils/pricing";
import { nextSevenDays, sessionsFor, occupiedSeats, formatLongDate } from "../utils/sessions";

const MAX_SEATS = 8;

export default function MovieDetailPage() {
  const { id } = useParams();
  const { movies, user, addReservation } = useApp();
  const navigate = useNavigate();
  const movie = movies.find((m) => m.id === Number(id));

  const days = useMemo(() => nextSevenDays(), []);
  const [date, setDate] = useState(days[0]);
  const [sessionId, setSessionId] = useState(null);
  const [selected, setSelected] = useState([]);
  const [types, setTypes] = useState({});
  const [done, setDone] = useState(null);
  const [message, setMessage] = useState("");

  if (!movie) {
    return (
      <section className="empty">
        <h1>Film bulunamadı</h1>
        <p>Aradığın film kaldırılmış olabilir.</p>
        <Link className="btn" to="/filmler">Filmlere dön</Link>
      </section>
    );
  }

  const sessions = sessionsFor(movie.id, date);
  const session = sessions.find((s) => s.id === sessionId);
  const occupied = session ? occupiedSeats(session.id) : new Set();

  function pickDate(d) { setDate(d); setSessionId(null); setSelected([]); setTypes({}); setMessage(""); }
  function pickSession(s) { setSessionId(s); setSelected([]); setTypes({}); setMessage(""); }
  function toggleSeat(seat) {
    setMessage("");
    setSelected((prev) => {
      if (prev.includes(seat)) return prev.filter((s) => s !== seat);
      if (prev.length >= MAX_SEATS) { setMessage(`Tek seferde en fazla ${MAX_SEATS} koltuk seçebilirsin.`); return prev; }
      return [...prev, seat];
    });
  }

  function confirm() {
    if (!user) { navigate("/giris", { state: { from: `/filmler/${movie.id}` } }); return; }
    const ticketTypes = selected.map((s) => types[s] ?? "tam");
    const { total } = calcTotal(date, ticketTypes);
    addReservation({ movieId: movie.id, movieTitle: movie.title, date, time: session.time, hall: session.hall.name, seats: selected, total, userEmail: user.email });
    setDone({ seats: selected, total, time: session.time, hall: session.hall.name });
    setSelected([]); setTypes({});
  }

  return (
    <article aria-labelledby="film-baslik">
      <p><Link to="/filmler">← Tüm filmler</Link></p>
      <div className="detail">
        <div className="poster poster--wide" style={{ backgroundColor: movie.color, borderRadius: "var(--radius)" }} role="img" aria-label={`${movie.title} afişi`}>
          {movie.title}
        </div>
        <header>
          <h1 id="film-baslik">{movie.title}</h1>
          <ul className="meta" aria-label="Film bilgileri">
            <li>{movie.genre}</li><li>{movie.duration} dk</li><li>Yaş sınırı: {movie.rating}</li>
          </ul>
          <p style={{ marginTop: "1rem" }}>{movie.synopsis}</p>
          <p className="muted">Her salon 100 kişiliktir (10 sıra × 10 koltuk).</p>
        </header>
      </div>

      {done && (
        <div className="alert alert--ok" role="status">
          Rezervasyonun alındı: {done.hall}, saat {done.time}, koltuk(lar) {done.seats.join(", ")}. Toplam {formatTL(done.total)}.
        </div>
      )}

      <section aria-labelledby="gun-baslik">
        <h2 id="gun-baslik">1. Gün seç</h2>
        <ul className="day-tabs">
          {days.map((d) => (
            <li key={d}>
              <button className="day-tab" aria-pressed={d === date} onClick={() => pickDate(d)}>
                {dayName(d)}<small>{formatLongDate(d)}</small>
                {isWednesday(d) && <span className="badge">Halk günü</span>}
              </button>
            </li>
          ))}
        </ul>

        <h2>2. Seans seç</h2>
        <ul className="session-list">
          {sessions.map((s) => (
            <li key={s.id}>
              <button className="session-btn" aria-pressed={s.id === sessionId} onClick={() => pickSession(s.id)}>
                {s.time}<small>{s.hall.name}</small>
              </button>
            </li>
          ))}
        </ul>
      </section>

      {session ? (
        <section aria-labelledby="koltuk-baslik">
          <h2 id="koltuk-baslik">3. Koltuk seç</h2>
          {message && <div className="alert alert--error" role="alert">{message}</div>}
          <div className="booking">
            <SeatMap occupied={occupied} selected={selected} onToggle={toggleSeat} hallName={session.hall.name} />
            <PriceSummary date={date} seats={selected} types={types}
              onTypeChange={(seat, t) => setTypes((p) => ({ ...p, [seat]: t }))} onConfirm={confirm} />
          </div>
          {!user && <p className="muted">Rezervasyonu tamamlamak için giriş yapman istenecek.</p>}
        </section>
      ) : (
        <p className="muted">Koltukları görmek için bir seans seç.</p>
      )}
    </article>
  );
}
