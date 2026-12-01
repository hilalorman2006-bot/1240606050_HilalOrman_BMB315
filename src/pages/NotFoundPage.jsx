import { Link } from "react-router-dom";

export default function NotFoundPage() {
  return (
    <section className="empty">
      <h1>Sayfa bulunamadı</h1>
      <p>Bu adreste bir sayfa yok. Filmlere dönüp seans seçebilirsin.</p>
      <Link className="btn" to="/filmler">Filmlere dön</Link>
    </section>
  );
}
