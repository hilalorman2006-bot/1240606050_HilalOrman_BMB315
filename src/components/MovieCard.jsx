import { Link } from "react-router-dom";
import { useApp } from "../context/AppContext";

export default function MovieCard({ movie }) {
  const { user } = useApp();
  return (
    <li>
      <article className="movie-card">
        <div className="poster" style={{ backgroundColor: movie.color }} role="img" aria-label={`${movie.title} afişi`}>
          {movie.title}
        </div>
        <div className="movie-card__body">
          <h2>{movie.title}</h2>
          <ul className="meta" aria-label="Film bilgileri">
            <li>{movie.genre}</li>
            <li>{movie.duration} dk</li>
            <li>{movie.rating}</li>
          </ul>
          <p className="muted">{movie.synopsis}</p>
          <div className="movie-card__actions">
            <Link className="btn" to={`/filmler/${movie.id}`}>Seans seç</Link>
            {user?.role === "admin" && (
              <Link className="btn btn--ghost" to={`/yonetim/film/${movie.id}/duzenle`}>Düzenle</Link>
            )}
          </div>
        </div>
      </article>
    </li>
  );
}
