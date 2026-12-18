// Sayfa numaralarını üretir: 1 … 4 5 6 … 20
function buildPages(page, totalPages) {
  const wanted = new Set([1, totalPages, page - 1, page, page + 1]);
  const list = [...wanted].filter((p) => p >= 1 && p <= totalPages).sort((a, b) => a - b);
  const out = [];
  list.forEach((p, i) => {
    if (i > 0 && p - list[i - 1] > 1) out.push(`gap-${p}`);
    out.push(p);
  });
  return out;
}

export default function Pagination({ page, totalPages, onChange }) {
  if (totalPages <= 1) return null;

  return (
    <nav className="pagination" aria-label="Sayfalama">
      <button type="button" className="btn btn--ghost" disabled={page <= 1} onClick={() => onChange(page - 1)}>
        ← Önceki
      </button>
      <ul className="pagination__list">
        {buildPages(page, totalPages).map((p) =>
          typeof p === "string" ? (
            <li key={p} aria-hidden="true" className="pagination__gap">…</li>
          ) : (
            <li key={p}>
              <button
                type="button"
                className="pagination__page"
                aria-current={p === page ? "page" : undefined}
                aria-label={`Sayfa ${p}`}
                onClick={() => onChange(p)}
              >
                {p}
              </button>
            </li>
          )
        )}
      </ul>
      <button type="button" className="btn btn--ghost" disabled={page >= totalPages} onClick={() => onChange(page + 1)}>
        Sonraki →
      </button>
    </nav>
  );
}
