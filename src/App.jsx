import { Routes, Route, Navigate, useLocation } from "react-router-dom";
import Header from "./components/Header";
import Footer from "./components/Footer";
import LoginPage from "./pages/LoginPage";
import MoviesPage from "./pages/MoviesPage";
import MovieDetailPage from "./pages/MovieDetailPage";
import MovieFormPage from "./pages/MovieFormPage";
import NotFoundPage from "./pages/NotFoundPage";
import { useApp } from "./context/AppContext";

function Protected({ children, adminOnly = false }) {
  const { user } = useApp();
  const location = useLocation();
  if (!user) return <Navigate to="/giris" state={{ from: location.pathname }} replace />;
  if (adminOnly && user.role !== "admin") return <Navigate to="/filmler" replace />;
  return children;
}

export default function App() {
  return (
    <>
      <a className="skip-link" href="#icerik">Ana içeriğe geç</a>
      <Header />
      <main id="icerik" tabIndex={-1}>
        <div className="container">
          <Routes>
            <Route path="/" element={<Navigate to="/filmler" replace />} />
            <Route path="/giris" element={<LoginPage />} />
            <Route path="/filmler" element={<MoviesPage />} />
            <Route path="/filmler/:id" element={<MovieDetailPage />} />
            <Route path="/yonetim/film/yeni" element={<Protected adminOnly><MovieFormPage /></Protected>} />
            <Route path="/yonetim/film/:id/duzenle" element={<Protected adminOnly><MovieFormPage /></Protected>} />
            <Route path="*" element={<NotFoundPage />} />
          </Routes>
        </div>
      </main>
      <Footer />
    </>
  );
}
