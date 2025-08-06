import { Link } from 'react-router-dom';

export default function Navbar() {
  return (
    <nav className="bg-gray-800 text-white p-4">
      <ul className="flex space-x-4">
        <li><Link to="/">Inicio</Link></li>
        <li><Link to="/tamales">Tamales</Link></li>
        <li><Link to="/bebidas">Bebidas</Link></li>
        <li><Link to="/combos">Combos</Link></li>
      </ul>
    </nav>
  );
}
