import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { getLocation, getSlots, createBooking } from "../api/api";

export default function LocationDetail() {
  const { id } = useParams();
  const [location, setLocation] = useState(null);
  const [slots, setSlots] = useState([]);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    getLocation(id).then(r => setLocation(r.data));
    getSlots(id).then(r => setSlots(r.data));
  }, [id]);

  const reserve = async (slotId) => {
    const token = localStorage.getItem("token");
    if (!token) return alert("Inicia sesión para reservar.");
    setLoading(true);
    try {
      const payload = { slotId: slotId, notes: "Reserva desde web" };
      await createBooking(payload);
      alert("Reserva realizada con éxito.");
      // recargar slots
      const r = await getSlots(id);
      setSlots(r.data);
    } catch (e) {
      alert(e.response?.data ?? e.message);
    } finally { setLoading(false); }
  };

  if (!location) return <div>Cargando...</div>;

  return (
    <div>
      <h1 className="text-2xl font-bold">{location.name}</h1>
      <p className="text-sm text-slate-500">{location.address}</p>
      <div className="mt-4">
        <h3 className="font-semibold">Horarios disponibles</h3>
        <div className="grid grid-cols-1 md:grid-cols-2 gap-2 mt-2">
          {slots.map(s => (
            <div key={s.id} className="p-3 bg-white rounded shadow flex justify-between items-center">
              <div>
                <div className="font-medium">{new Date(s.startsAt).toLocaleString()}</div>
                <div className="text-xs text-slate-500">{s.isBooked ? "Reservado" : "Disponible"}</div>
              </div>
              <div>
                <button disabled={s.isBooked || loading} onClick={() => reserve(s.id)}
                  className={`px-3 py-1 rounded ${s.isBooked ? 'bg-gray-300' : 'bg-emerald-600 text-white'}`}>
                  {s.isBooked ? 'Ocupado' : 'Reservar'}
                </button>
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
}
