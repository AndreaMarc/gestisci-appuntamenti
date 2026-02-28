import { useState, useEffect } from 'react';
import './AppointmentsList.css';
import { config } from '../config';

interface Appointment {
  id: number;
  title: string;
  startDateTime: string;
  endDateTime: string;
  status: string;
  problemType: string;
  clientName: string;
  serviceName: string;
  servicePrice: number;
}

export const AppointmentsList = () => {
  const [appointments, setAppointments] = useState<Appointment[]>([]);
  const [filteredAppointments, setFilteredAppointments] = useState<Appointment[]>([]);
  const [statusFilter, setStatusFilter] = useState('all');
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    fetchAppointments();
  }, []);

  useEffect(() => {
    if (statusFilter === 'all') {
      setFilteredAppointments(appointments);
    } else {
      setFilteredAppointments(appointments.filter(a => a.status === statusFilter));
    }
  }, [statusFilter, appointments]);

  const fetchAppointments = async () => {
    try {
      const response = await fetch(`${config.apiUrl}/api/appointments`);
      const data = await response.json();
      setAppointments(data);
      setFilteredAppointments(data);
    } catch (error) {
      console.error('Errore:', error);
    } finally {
      setLoading(false);
    }
  };

  const getStatusBadgeClass = (status: string) => {
    const classes: Record<string, string> = {
      'Pending': 'badge-pending',
      'Confirmed': 'badge-confirmed',
      'Completed': 'badge-completed',
      'Cancelled': 'badge-cancelled'
    };
    return classes[status] || 'badge-default';
  };

  const getStatusLabel = (status: string) => {
    const labels: Record<string, string> = {
      'Pending': 'In Attesa',
      'Confirmed': 'Confermato',
      'Completed': 'Completato',
      'Cancelled': 'Cancellato',
      'Scheduled': 'Programmato'
    };
    return labels[status] || status;
  };

  if (loading) return <div className="loading">Caricamento...</div>;

  return (
    <div className="appointments-list">
      <div className="list-header">
        <h1>Tutti gli Appuntamenti</h1>
        <div className="filters">
          <label>Filtra per stato:</label>
          <select value={statusFilter} onChange={(e) => setStatusFilter(e.target.value)}>
            <option value="all">Tutti</option>
            <option value="Pending">In Attesa</option>
            <option value="Confirmed">Confermati</option>
            <option value="Completed">Completati</option>
            <option value="Cancelled">Cancellati</option>
          </select>
        </div>
      </div>

      <div className="appointments-count">
        Totale: {filteredAppointments.length} appuntamenti
      </div>

      <div className="appointments-grid">
        {filteredAppointments.length === 0 ? (
          <p className="no-appointments">Nessun appuntamento trovato</p>
        ) : (
          filteredAppointments.map((apt) => (
            <div key={apt.id} className="appointment-card">
              <div className="apt-header">
                <h3>{apt.title}</h3>
                <span className={`badge ${getStatusBadgeClass(apt.status)}`}>
                  {getStatusLabel(apt.status)}
                </span>
              </div>
              <div className="apt-body">
                <p><strong>Cliente:</strong> {apt.clientName}</p>
                <p><strong>Servizio:</strong> {apt.serviceName}</p>
                {apt.problemType && <p><strong>Problema:</strong> {apt.problemType}</p>}
                <p><strong>Data:</strong> {new Date(apt.startDateTime).toLocaleString('it-IT')}</p>
                <p><strong>Prezzo:</strong> €{apt.servicePrice.toFixed(2)}</p>
              </div>
            </div>
          ))
        )}
      </div>
    </div>
  );
};
