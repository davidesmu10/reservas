import { Routes, Route } from "react-router-dom";
import Home from "./pages/Home";
import LocationDetail from "./pages/LocationDetail";
import Login from "./pages/Login";
import Register from "./pages/Register";
import MyBookings from "./pages/MyBookings";
import Navbar from "./components/Navbar";

export default function App() {
  return (
    <div className="min-h-screen flex flex-col bg-gradient-to-b from-slate-50 to-slate-100">
      {/* Navbar */}
      <Navbar />

      {/* Main content */}
      <main className="flex-1 w-full max-w-6xl mx-auto px-6 py-6">
        <Routes>
          <Route path="/" element={<Home />} />
          <Route path="/locations/:id" element={<LocationDetail />} />
          <Route path="/login" element={<Login />} />
          <Route path="/register" element={<Register />} />
          <Route path="/my-bookings" element={<MyBookings />} />
        </Routes>
      </main>

      {/* Footer */}
      <footer className="bg-white border-t shadow-sm py-4">
        <div className="max-w-6xl mx-auto px-6 flex justify-between items-center text-sm text-slate-600">
          <p>© {new Date().getFullYear()} BookingApp. Todos los derechos reservados.</p>
          <p className="text-slate-500">Hecho con ❤️ en React + Vite</p>
        </div>
      </footer>
    </div>
  );
}
