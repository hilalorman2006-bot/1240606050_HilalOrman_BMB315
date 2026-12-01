import { NavLink, Link, useNavigate } from "react-router-dom";
import { useApp } from "../context/AppContext";

export default function Header() {
  const { user, logout } = useApp();
  const navigate = useNavigate();

  return (
    <header className="site-header">
      <div className="container site-header__inner">
        <Link to="/" className="brand">🎬 Kahve Sineması</Link>
        <nav className="main-nav" aria-label="Ana menü">
          <ul>
            <li><NavLink to="/filmler" className={({ isActive }) => (isActive ? "active" : "")}>Filmler</NavLink></li>
            {user?.role === "admin" && (
              <li><NavLink to="/yonetim/film/yeni" className={({ isActive }) => (isActive ? "active" : "")}>Film ekle</NavLink></li>
            )}
            {user ? (
              <>
                <li className="user-chip">{user.name}</li>
                <li><button className="link" onClick={() => { logout(); navigate("/"); }}>Çıkış yap</button></li>
              </>
            ) : (
              <li><NavLink to="/giris" className={({ isActive }) => (isActive ? "active" : "")}>Giriş yap</NavLink></li>
            )}
          </ul>
        </nav>
      </div>
    </header>
  );
}
