import { useEffect, useState } from "react";
import { getLocations } from "../api/api";
import { Link } from "react-router-dom";

export default function Home() {
  const [locations, setLocations] = useState([]);
  useEffect(() => { getLocations().then(r => setLocations(r.data)); }, []);
  return (
    <div>
      <h1 className="text-2xl font-bold mb-4">Ubicaciones</h1>
      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        {locations.map(l => (
          <div key={l.id} className="bg-white p-4 rounded shadow">
            <h2 className="font-semibold">{l.name}</h2>
            <p className="text-sm text-slate-500">{l.address}</p>
            <p className="text-xs text-slate-400">{l.type}</p>
            <Link to={`/locations/${l.id}`} className="mt-2 inline-block text-sm text-emerald-600">Ver horarios</Link>
          </div>
        ))}
      </div>
    </div>
  );
}
