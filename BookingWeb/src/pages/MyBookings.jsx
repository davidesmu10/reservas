import { useEffect, useState } from "react";
import { getMyBookings, cancelBooking } from "../api/api";

export default function MyBookings() {
  const [bookings, setBookings] = useState([]);

  useEffect(() => { load(); }, []);
  const load = async () => {
    const res = await getMyBookings();
    setBookings(res.data);
  };

  const cancel = async (id) => {
    if (!confirm("Confirmar cancelación")) return;
    await cancelBooking(id);
    await load();
  };

  return (
    <div>
      <h1 className="text-2xl font-bold mb-4">Mis reservas</h1>
      {bookings.length === 0 && <div>No tienes reservas.</div>}
      <div className="space-y-3">
        {bookings.map(b => (
          <div key={b.id} className="bg-white p-3 rounded shadow flex justify-between items-center">
            <div>
              <div className="font-semibold">{b.location.name}</div>
              <div className="text-sm text-slate-500">{new Date(b.slot.startsAt).toLocaleString()}</div>
              <div className="text-xs text-slate-400">Estado: {b.status}</div>
            </div>
            <div>
              {b.status !== "Cancelled" && <button onClick={()=>cancel(b.id)} className="px-3 py-1 bg-rose-500 text-white rounded">Cancelar</button>}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}
