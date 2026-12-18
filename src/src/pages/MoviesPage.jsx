import { useEffect, useState } from "react";
import { useSearchParams } from "react-router-dom";
import { useApp } from "../context/AppContext";
import MovieCard from "../components/MovieCard";
import Pagination from "../components/Pagination";
import { genres } from "../data/movies";
import { fetchMovies } from "../services/api";
import { PRICES, SERVICE_FEE, formatTL } from "../utils/pricing";

const PAGE_SIZE = 6;
const DEFAULT_SORT = "title-asc";
const SORTS = [
  { value: "title-asc", label: "Ada göre (A → Z)" },
  { value: "title-desc", label: "Ada göre (Z → A)" },
  { value: "duration-asc", label: "Süre (kısadan uzuna)" },
  { value: "duration-desc", label: "Süre (uzundan kısaya)" },
  { value: "newest-desc", label: "En yeni eklenenler" },
];

// API'ye ulaşılamazsa aynı kuralları yerel örnek veriye uygular (arama + filtre + sıralama + sayfalama)
function localList(movies, { search, genre, sort, page }) {
  const term = search.trim().toLocaleLowerCase("tr");
  const [field, order] = sort.split("-");
  const dir = order === "desc" ? -1 : 1;

  const filtered = movies
    .filter((m) =>
      (!term || m.title.toLocaleLowerCase("tr").includes(term) || m.synopsis.toLocaleLowerCase("tr").includes(term)) &&
      (!genre || m.genre === genre))
    .sort((a, b) => {
      if (field === "duration") return (a.duration - b.duration) * dir || a.id - b.id;
      if (field === "newest") return (a.id - b.id) * dir;
      return a.title.localeCompare(b.title, "tr") * dir || a.id - b.id;
    });

  const totalCount = filtered.length;
  const totalPages = Math.ceil(totalCount / PAGE_SIZE);
  const start = (page - 1) * PAGE_SIZE;
  return { items: filtered.slice(start, start + PAGE_SIZE), page, pageSize: PAGE_SIZE, totalCount, totalPages };
}

export default function MoviesPage() {
  const { movies } = useApp();
  const [params, setParams] = useSearchParams();

  // Liste durumu adres çubuğunda tutulur: ?q=kahve&tur=Dram&sirala=duration-desc&sayfa=2
  const search = params.get("q") ?? "";
  const genre = params.get("tur") ?? "";
  const sortParam = params.get("sirala");
  const sort = SORTS.some((s) => s.value === sortParam) ? sortParam : DEFAULT_SORT;
  const page = Math.max(1, parseInt(params.get("sayfa") ?? "1", 10) || 1);

  const [searchInput, setSearchInput] = useState(search);
  const [result, setResult] = useState({ items: [], totalCount: 0, totalPages: 0, page: 1 });
  const [loading, setLoading] = useState(true);
  const [offline, setOffline] = useState(false);

  function update(changes) {
    setParams((prev) => {
      const next = new URLSearchParams(prev);
      for (const [key, value] of Object.entries(changes)) {
        if (value === "" || value == null) next.delete(key);
        else next.set(key, String(value));
      }
      return next;
    }, { replace: true });
  }

  // Yazarken her tuşta istek atmamak için arama 350 ms bekletilir
  useEffect(() => {
    if (searchInput.trim() === search) return;
    const timer = setTimeout(() => update({ q: searchInput.trim(), sayfa: "" }), 350);
    return () => clearTimeout(timer);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [searchInput]);

  // Veriyi sunucudan çek; önceki istek varsa iptal et
  useEffect(() => {
    const controller = new AbortController();
    const [sortField, order] = sort.split("-");
    setLoading(true);

    fetchMovies({ search, genre, sort: sortField, order, page, pageSize: PAGE_SIZE }, controller.signal)
      .then((data) => { setResult(data); setOffline(false); })
      .catch((err) => {
        if (err.name === "AbortError") return;
        setResult(localList(movies, { search, genre, sort, page }));
        setOffline(true);
      })
      .finally(() => { if (!controller.signal.aborted) setLoading(false); });

    return () => controller.abort();
  }, [search, genre, sort, page, movies]);

  // Adresten geçersiz büyük sayfa numarası gelirse son sayfaya dön
  useEffect(() => {
    if (!loading && result.totalPages > 0 && page > result.totalPages) update({ sayfa: result.totalPages });
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [loading, result.totalPages, page]);

  function changePage(p) {
    update({ sayfa: p === 1 ? "" : p });
    window.scrollTo({ top: 0, behavior: "smooth" });
  }

  function clearFilters() {
    setSearchInput("");
    setParams({}, { replace: true });
  }

  const hasFilter = search || genre;

  return (
    <section aria-labelledby="filmler-baslik">
      <header className="page-head">
        <h1 id="filmler-baslik">Vizyondaki filmler</h1>
        <p>
          Haftanın her günü seans var. Çarşamba halk günü biletler {formatTL(PRICES.halk)}; diğer günler öğrenci{" "}
          {formatTL(PRICES.ogrenci)}, tam {formatTL(PRICES.tam)}. Her bilete {formatTL(SERVICE_FEE)} hizmet bedeli eklenir.
        </p>
      </header>

      {offline && (
        <p className="notice" role="status">
          Sunucuya ulaşılamadı; örnek veriler gösteriliyor. API'nin çalıştığından emin olun.
        </p>
      )}

      <form className="toolbar" role="search" aria-label="Film ara ve filtrele" onSubmit={(e) => e.preventDefault()}>
        <div className="form-field">
          <label htmlFor="arama">Film ara</label>
          <input id="arama" type="search" maxLength={100} value={searchInput}
            onChange={(e) => setSearchInput(e.target.value)} placeholder="Örn. Kahve" />
        </div>
        <div className="form-field">
          <label htmlFor="tur">Tür</label>
          <select id="tur" value={genre} onChange={(e) => update({ tur: e.target.value, sayfa: "" })}>
            <option value="">Tümü</option>
            {genres.map((g) => <option key={g} value={g}>{g}</option>)}
          </select>
        </div>
        <div className="form-field">
          <label htmlFor="sirala">Sırala</label>
          <select id="sirala" value={sort}
            onChange={(e) => update({ sirala: e.target.value === DEFAULT_SORT ? "" : e.target.value, sayfa: "" })}>
            {SORTS.map((s) => <option key={s.value} value={s.value}>{s.label}</option>)}
          </select>
        </div>
      </form>

      <p className="result-info" aria-live="polite">
        {loading ? "Yükleniyor…" : `${result.totalCount} film bulundu` +
          (result.totalPages > 1 ? ` · Sayfa ${result.page} / ${result.totalPages}` : "")}
      </p>

      {!loading && result.totalCount === 0 ? (
        <div className="empty">
          <p>Aramana uyan film bulunamadı. Filtreleri temizleyip tekrar dene.</p>
          {hasFilter && <button className="btn btn--ghost" onClick={clearFilters}>Filtreleri temizle</button>}
        </div>
      ) : (
        <ul className={`movie-grid${loading ? " loading" : ""}`} aria-busy={loading}>
          {result.items.map((m) => <MovieCard key={m.id} movie={m} />)}
        </ul>
      )}

      <Pagination page={result.page || page} totalPages={result.totalPages} onChange={changePage} />
    </section>
  );
}
