import axios from "axios";

const BASE = import.meta.env.VITE_API_BASE || "http://localhost:5000/api";
const api = axios.create({ baseURL: BASE });

export function setAuthToken(token) {
  if (token) api.defaults.headers.common["Authorization"] = `Bearer ${token}`;
  else delete api.defaults.headers.common["Authorization"];
}

// Auth
export const register = (data) => api.post("/auth/register", data);
export const login = (data) => api.post("/auth/login", data);

// Locations & slots
export const getLocations = () => api.get("/locations");
export const getLocation = (id) => api.get(`/locations/${id}`);
export const getSlots = (locationId, params) => api.get(`/locations/${locationId}/slots`, { params });

// Bookings
export const createBooking = (payload) => api.post("/bookings", payload);
export const getMyBookings = () => api.get("/bookings");
export const cancelBooking = (id) => api.post(`/bookings/${id}/cancel`);
