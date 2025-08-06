import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import Navbar from './components/Navbar';
import Tamales from './pages/Tamales';
import Bebidas from './pages/Bebidas';
import Combos from './pages/Combos';

function App() {
  return (
    <Router>
      <Navbar />
      <Routes>
        <Route path="/tamales" element={<Tamales />} />
        <Route path="/bebidas" element={<Bebidas />} />
        <Route path="/combos" element={<Combos />} />
        <Route path="/" element={<div className="p-4">Bienvenido a La Cazuela Chapina</div>} />
      </Routes>
    </Router>
  );
}

export default App;
