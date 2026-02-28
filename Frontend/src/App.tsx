import { BrowserRouter as Router, Routes, Route, Link } from 'react-router-dom';
import { Home } from './pages/Home';
import { RequestAppointment } from './pages/RequestAppointment';
import { AdminDashboard } from './pages/AdminDashboard';
import { AppointmentsList } from './pages/AppointmentsList';

function App() {
  return (
    <Router>
      <div className="app">
        <nav className="navbar">
          <h1>Gestione Appuntamenti</h1>
          <div className="nav-links">
            <Link to="/">Home</Link>
            <Link to="/richiedi-appuntamento">Richiedi Appuntamento</Link>
            <Link to="/appuntamenti">Lista Appuntamenti</Link>
            <Link to="/admin">Dashboard Admin</Link>
          </div>
        </nav>
        <Routes>
          <Route path="/" element={<Home />} />
          <Route path="/richiedi-appuntamento" element={<RequestAppointment />} />
          <Route path="/appuntamenti" element={<AppointmentsList />} />
          <Route path="/admin" element={<AdminDashboard />} />
          <Route path="/clienti" element={<div className="page">Gestione Clienti</div>} />
          <Route path="/servizi" element={<div className="page">Gestione Servizi</div>} />
          <Route path="/impostazioni" element={<div className="page">Impostazioni</div>} />
        </Routes>
      </div>
    </Router>
  );
}

export default App;
