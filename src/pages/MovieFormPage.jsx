import { useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { useApp } from "../context/AppContext";
import { genres, ratings } from "../data/movies";

const empty = { title: "", genre: "Dram", duration: 100, rating: "Genel", synopsis: "", color: "#b08a5f" };

export default function MovieFormPage() {
  const { id } = useParams();
  const { movies, saveMovie } = useApp();
  const navigate = useNavigate();
  const existing = id ? movies.find((m) => m.id === Number(id)) : null;
  const [form, setForm] = useState(existing ?? empty);
  const [errors, setErrors] = useState({});

  const set = (k) => (e) => setForm((f) => ({ ...f, [k]: e.target.value }));

  function validate() {
    const err = {};
    if (form.title.trim().length < 2) err.title = "Film adı en az 2 karakter olmalı.";
    if (!(Number(form.duration) >= 30 && Number(form.duration) <= 300)) err.duration = "Süre 30 ile 300 dakika arasında olmalı.";
    if (form.synopsis.trim().length < 10) err.synopsis = "Özet en az 10 karakter olmalı.";
    return err;
  }

  function handleSubmit(e) {
    e.preventDefault();
    const err = validate();
    setErrors(err);
    if (Object.keys(err).length) return;
    saveMovie({ ...form, title: form.title.trim(), synopsis: form.synopsis.trim(), duration: Number(form.duration) });
    navigate("/filmler");
  }

  if (id && !existing) return <p className="alert alert--error">Düzenlenecek film bulunamadı.</p>;

  return (
    <section aria-labelledby="form-baslik">
      <header className="page-head">
        <h1 id="form-baslik">{existing ? "Filmi düzenle" : "Yeni film ekle"}</h1>
        <p>Film bilgilerini doldur ve kaydet. Seanslar otomatik olarak haftanın her günü için oluşturulur.</p>
      </header>
      <form className="panel" onSubmit={handleSubmit} noValidate>
        <div className="form-grid">
          <div className="form-field">
            <label htmlFor="title">Film adı</label>
            <input id="title" value={form.title} onChange={set("title")} aria-invalid={!!errors.title} aria-describedby={errors.title ? "title-err" : undefined} />
            {errors.title && <span id="title-err" className="error">{errors.title}</span>}
          </div>
          <div className="form-field">
            <label htmlFor="duration">Süre (dakika)</label>
            <input id="duration" type="number" min="30" max="300" value={form.duration} onChange={set("duration")} aria-invalid={!!errors.duration} aria-describedby={errors.duration ? "dur-err" : undefined} />
            {errors.duration && <span id="dur-err" className="error">{errors.duration}</span>}
          </div>
          <div className="form-field">
            <label htmlFor="genre">Tür</label>
            <select id="genre" value={form.genre} onChange={set("genre")}>
              {genres.map((g) => <option key={g}>{g}</option>)}
            </select>
          </div>
          <div className="form-field">
            <label htmlFor="rating">Yaş sınırı</label>
            <select id="rating" value={form.rating} onChange={set("rating")}>
              {ratings.map((r) => <option key={r}>{r}</option>)}
            </select>
          </div>
        </div>
        <div className="form-field">
          <label htmlFor="color">Afiş rengi</label>
          <input id="color" type="color" value={form.color} onChange={set("color")} />
          <span className="hint">Afiş görseli yerine bu renk kullanılır.</span>
        </div>
        <div className="form-field">
          <label htmlFor="synopsis">Özet</label>
          <textarea id="synopsis" rows="4" value={form.synopsis} onChange={set("synopsis")} aria-invalid={!!errors.synopsis} aria-describedby={errors.synopsis ? "syn-err" : undefined} />
          {errors.synopsis && <span id="syn-err" className="error">{errors.synopsis}</span>}
        </div>
        <div className="form-actions">
          <button type="submit" className="btn">Kaydet</button>
          <button type="button" className="btn btn--ghost" onClick={() => navigate("/filmler")}>Vazgeç</button>
        </div>
      </form>
    </section>
  );
}
