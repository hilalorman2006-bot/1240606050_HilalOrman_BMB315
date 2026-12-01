import { useMemo, useState } from "react";
import { useApp } from "../context/AppContext";
import MovieCard from "../components/MovieCard";
import { genres } from "../data/movies";
import { PRICES, SERVICE_FEE, formatTL } from "../utils/pricing";

export default function MoviesPage() {
  const { movies } = useApp();
  const [query, setQuery] = useState("");
  const [genre, setGenre] = useState("");

  const filtered = useMemo(
    () => movies.filter((m) =>
      m.title.toLowerCase().includes(query.trim().toLowerCase()) && (!genre || m.genre === genre)),
    [movies, query, genre]
  );

  return (
    <section aria-labelledby="filmler-baslik">
      <header className="page-head">
        <h1 id="filmler-baslik">Vizyondaki filmler</h1>
        <p>
          Haftanın her günü seans var. Çarşamba halk günü biletler {formatTL(PRICES.halk)}; diğer günler öğrenci{" "}
          {formatTL(PRICES.ogrenci)}, tam {formatTL(PRICES.tam)}. Her bilete {formatTL(SERVICE_FEE)} hizmet bedeli eklenir.
        </p>
      </header>

      <form className="toolbar" role="search" aria-label="Film ara" onSubmit={(e) => e.preventDefault()}>
        <div className="form-field">
          <label htmlFor="arama">Film adı</label>
          <input id="arama" type="search" value={query} onChange={(e) => setQuery(e.target.value)} placeholder="Örn. Kahve" />
        </div>
        <div className="form-field">
          <label htmlFor="tur">Tür</label>
          <select id="tur" value={genre} onChange={(e) => setGenre(e.target.value)}>
            <option value="">Tümü</option>
            {genres.map((g) => <option key={g} value={g}>{g}</option>)}
          </select>
        </div>
      </form>

      <p className="visually-hidden" aria-live="polite">{filtered.length} film bulundu</p>
      {filtered.length === 0 ? (
        <div className="empty">
          <p>Aramana uyan film bulunamadı. Filtreleri temizleyip tekrar dene.</p>
          <button className="btn btn--ghost" onClick={() => { setQuery(""); setGenre(""); }}>Filtreleri temizle</button>
        </div>
      ) : (
        <ul className="movie-grid">
          {filtered.map((m) => <MovieCard key={m.id} movie={m} />)}
        </ul>
      )}
    </section>
  );
}
