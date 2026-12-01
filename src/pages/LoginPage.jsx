import { useState } from "react";
import { useNavigate, useLocation } from "react-router-dom";
import { useApp } from "../context/AppContext";

export default function LoginPage() {
  const { login } = useApp();
  const navigate = useNavigate();
  const location = useLocation();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");

  function handleSubmit(e) {
    e.preventDefault();
    if (!email || !password) { setError("E-posta ve şifre alanlarını doldurun."); return; }
    if (login(email, password)) navigate(location.state?.from ?? "/filmler", { replace: true });
    else setError("E-posta veya şifre hatalı. Bilgilerinizi kontrol edip tekrar deneyin.");
  }

  return (
    <section className="auth-wrap" aria-labelledby="giris-baslik">
      <div className="panel">
        <h1 id="giris-baslik">Giriş yap</h1>
        <p className="muted">Bilet almak ve rezervasyonlarını yönetmek için hesabınla giriş yap.</p>
        {error && <div className="alert alert--error" role="alert">{error}</div>}
        <form onSubmit={handleSubmit} noValidate>
          <div className="form-field">
            <label htmlFor="email">E-posta</label>
            <input id="email" type="email" autoComplete="username" value={email}
              onChange={(e) => setEmail(e.target.value)} aria-invalid={!!error} />
          </div>
          <div className="form-field">
            <label htmlFor="password">Şifre</label>
            <input id="password" type="password" autoComplete="current-password" value={password}
              onChange={(e) => setPassword(e.target.value)} aria-invalid={!!error} />
          </div>
          <button type="submit" className="btn btn--block">Giriş yap</button>
        </form>
        <aside className="demo-box" aria-label="Örnek kullanıcı bilgileri">
          <strong>Örnek hesaplar</strong>
          <p>Kullanıcı: <code>ogrenci@example.com</code> / <code>Demo123!</code></p>
          <p>Yönetici: <code>admin@example.com</code> / <code>Admin123!</code></p>
        </aside>
      </div>
    </section>
  );
}
