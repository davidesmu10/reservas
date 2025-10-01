import { Link, useNavigate } from "react-router-dom";
import { setAuthToken } from "../api/api";

export default function Navbar() {
  const navigate = useNavigate();
  const token = localStorage.getItem("token");
  const email = localStorage.getItem("email");

  const logout = () => {
    localStorage.removeItem("token");
    localStorage.removeItem("email");
    setAuthToken(null);
    navigate("/");
  };

  return (
    <nav className="sticky top-0 z-50 bg-white/80 backdrop-blur shadow-md">
      <div className="max-w-6xl mx-auto px-6 py-3 flex justify-between items-center">
        {/* Logo */}
        <Link
          to="/"
          className="text-2xl font-extrabold text-emerald-600 tracking-tight hover:text-emerald-700 transition"
        >
          Booking<span className="text-rose-500">App</span>
        </Link>

        {/* Links */}
        <div className="flex items-center gap-5">
          <Link
            to="/"
            className="text-slate-600 hover:text-emerald-600 text-sm font-medium transition"
          >
            Ubicaciones
          </Link>

          {token ? (
            <>
              <Link
                to="/my-bookings"
                className="text-slate-600 hover:text-emerald-600 text-sm font-medium transition"
              >
                Mis Reservas
              </Link>

              <div className="px-3 py-1 text-sm bg-slate-100 rounded-full text-slate-700">
                {email}
              </div>

              <button
                onClick={logout}
                className="px-4 py-1.5 bg-rose-500 text-white text-sm font-medium rounded-full shadow hover:bg-rose-600 transition"
              >
                Cerrar sesión
              </button>
            </>
          ) : (
            <Link
              to="/login"
              className="px-4 py-1.5 bg-emerald-600 text-white text-sm font-medium rounded-full shadow hover:bg-emerald-700 transition"
            >
              Ingresar
            </Link>
          )}
        </div>
      </div>
    </nav>
  );
}
