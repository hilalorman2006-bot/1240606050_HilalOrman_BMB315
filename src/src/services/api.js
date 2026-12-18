// API istemcisi. Adres .env dosyasındaki VITE_API_URL değişkeninden gelir (koda gömülmez).
const BASE_URL = (import.meta.env.VITE_API_URL || "http://localhost:5000").replace(/\/+$/, "");

/**
 * Sayfalı film listesi.
 * Parametreler URLSearchParams ile kodlanır; kullanıcı girdisi URL'ye ham eklenmez.
 */
export async function fetchMovies({ search, genre, sort, order, page, pageSize }, signal) {
  const qs = new URLSearchParams();
  if (search) qs.set("search", search);
  if (genre) qs.set("genre", genre);
  qs.set("sort", sort);
  qs.set("order", order);
  qs.set("page", String(page));
  qs.set("pageSize", String(pageSize));

  const res = await fetch(`${BASE_URL}/api/movies?${qs}`, {
    signal,
    headers: { Accept: "application/json" },
  });
  if (!res.ok) throw new Error(`API hatası: ${res.status}`);
  return res.json(); // { items, page, pageSize, totalCount, totalPages, hasPrevious, hasNext }
}
