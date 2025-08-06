import { useEffect, useState } from 'react';
import api from '../api/axios';

export default function Tamales() {
  const [tamales, setTamales] = useState([]);

  useEffect(() => {
    api.get('/tamales')
      .then(res => setTamales(res.data))
      .catch(err => console.error(err));
  }, []);

  return (
    <div className="p-4">
      <h1 className="text-xl font-bold mb-4">Tamales Disponibles</h1>
      <ul>
        {tamales.map(tamal => (
          <li key={tamal.id}>
            {tamal.nombre} - Q{tamal.precio}
          </li>
        ))}
      </ul>
    </div>
  );
}
