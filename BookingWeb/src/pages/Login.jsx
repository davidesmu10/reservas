import { useState } from "react";
import { login, setAuthToken } from "../api/api";
import { useNavigate } from "react-router-dom";

export default function Login() {
  const [email,setEmail]=useState(""); const [password,setPassword]=useState("");
  const navigate = useNavigate();

  const submit = async (e) => {
    e.preventDefault();
    try {
      const res = await login({ email, password });
      const { token, email: userEmail } = res.data;
      localStorage.setItem("token", token);
      localStorage.setItem("email", userEmail);
      setAuthToken(token);
      navigate("/");
    } catch (err) { alert("Credenciales inválidas"); }
  };

  return (
    <div className="max-w-md mx-auto bg-white p-6 rounded shadow">
      <h2 className="text-xl font-bold mb-4">Iniciar sesión</h2>
      <form onSubmit={submit} className="space-y-3">
        <input value={email} onChange={e=>setEmail(e.target.value)} placeholder="Email" className="w-full border rounded p-2" />
        <input value={password} onChange={e=>setPassword(e.target.value)} type="password" placeholder="Contraseña" className="w-full border rounded p-2" />
        <button className="w-full bg-emerald-600 text-white py-2 rounded">Ingresar</button>
      </form>
    </div>
  );
}
