import { useEffect, useState } from 'react';
import api from '../api/axios';

export default function Bebidas() {
  const [bebidas, setBebidas] = useState([]);

  useEffect(() => {
    api.get('/bebidas')
      .then(res => setBebidas(res.data))
      .catch(err => console.error(err));
  }, []);

  return (
    <div className="p-4">
      <h1 className="text-xl font-bold mb-4">Bebidas Disponibles</h1>
      <ul>
        {bebidas.map(bebida => (
          <li key={bebida.id}>
            {bebida.nombre} - Q{bebida.precio}
          </li>
        ))}
      </ul>
    </div>
  );
}
