import axios from 'axios';

const api = axios.create({
  baseURL: 'https://localhost:5001/api', // cambia si usas otro puerto
});

export default api;
