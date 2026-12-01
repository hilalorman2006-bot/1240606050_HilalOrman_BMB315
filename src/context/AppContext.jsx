import { createContext, useContext, useEffect, useMemo, useState } from "react";
import { initialMovies } from "../data/movies";

// Ön yüz aşamasında kimlik doğrulama ve veri geçicidir (localStorage).
// Arka uç hazır olunca bu dosya API çağrılarıyla değiştirilecek.
const AppContext = createContext(null);

const DEMO_USERS = [
  { email: "ogrenci@example.com", password: "Demo123!", name: "Deniz Öğrenci", role: "user" },
  { email: "admin@example.com", password: "Admin123!", name: "Yönetici", role: "admin" },
];

function load(key, fallback) {
  try { const v = localStorage.getItem(key); return v ? JSON.parse(v) : fallback; }
  catch { return fallback; }
}

export function AppProvider({ children }) {
  const [user, setUser] = useState(() => load("kahve_user", null));
  const [movies, setMovies] = useState(() => load("kahve_movies", initialMovies));
  const [reservations, setReservations] = useState(() => load("kahve_reservations", []));

  useEffect(() => localStorage.setItem("kahve_movies", JSON.stringify(movies)), [movies]);
  useEffect(() => localStorage.setItem("kahve_reservations", JSON.stringify(reservations)), [reservations]);
  useEffect(() => {
    if (user) localStorage.setItem("kahve_user", JSON.stringify(user));
    else localStorage.removeItem("kahve_user");
  }, [user]);

  const value = useMemo(() => ({
    user, movies, reservations,
    login(email, password) {
      const found = DEMO_USERS.find((u) => u.email === email.trim().toLowerCase() && u.password === password);
      if (!found) return false;
      setUser({ email: found.email, name: found.name, role: found.role });
      return true;
    },
    logout() { setUser(null); },
    saveMovie(movie) {
      setMovies((prev) => movie.id
        ? prev.map((m) => (m.id === movie.id ? movie : m))
        : [...prev, { ...movie, id: Math.max(0, ...prev.map((m) => m.id)) + 1 }]);
    },
    addReservation(r) { setReservations((prev) => [...prev, { ...r, id: Date.now() }]); },
  }), [user, movies, reservations]);

  return <AppContext.Provider value={value}>{children}</AppContext.Provider>;
}

export const useApp = () => useContext(AppContext);
