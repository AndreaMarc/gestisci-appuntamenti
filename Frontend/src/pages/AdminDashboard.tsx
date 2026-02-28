import { useState, useEffect } from 'react';
import './AdminDashboard.css';
import { config } from '../config';

interface Appointment {
  id: number;
  title: string;
  startDateTime: string;
  endDateTime: string;
  status: string;
  problemType: string;
  notes: string;
  clientName: string;
  clientEmail: string;
  clientPhone: string;
  serviceName: string;
}

export const AdminDashboard = () => {
  const [pendingAppointments, setPendingAppointments] = useState<Appointment[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    fetchPendingAppointments();
  }, []);

  const fetchPendingAppointments = async () => {
    try {
      const response = await fetch(`${config.apiUrl}/api/appointments?status=Pending`);
      const data = await response.json();
      setPendingAppointments(data);
    } catch (error) {
      console.error('Errore caricamento richieste:', error);
    } finally {
      setLoading(false);
    }
  };

  const updateAppointmentStatus = async (id: number, status: string) => {
    try {
      await fetch(`${config.apiUrl}/api/appointments/${id}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ status })
      });
      fetchPendingAppointments();
    } catch (error) {
      console.error('Errore aggiornamento:', error);
    }
  };

  if (loading) return <div className="loading">Caricamento...</div>;

  return (
    <div className="admin-dashboard">
      <h1>Dashboard Amministrazione</h1>
      <div className="stats-grid">
        <div className="stat-card">
          <h3>{pendingAppointments.length}</h3>
          <p>Richieste in Attesa</p>
        </div>
      </div>

      <div className="pending-requests">
        <h2>Richieste Pendenti</h2>
        {pendingAppointments.length === 0 ? (
          <p className="no-requests">Nessuna richiesta in attesa</p>
        ) : (
          <div className="requests-grid">
            {pendingAppointments.map((apt) => (
              <div key={apt.id} className="request-card">
                <div className="request-header">
                  <h3>{apt.title}</h3>
                  <span className="badge-pending">{apt.status}</span>
                </div>
                <div className="request-details">
                  <p><strong>Cliente:</strong> {apt.clientName}</p>
                  <p><strong>Email:</strong> {apt.clientEmail}</p>
                  <p><strong>Telefono:</strong> {apt.clientPhone}</p>
                  <p><strong>Problema:</strong> {apt.problemType}</p>
                  <p><strong>Data richiesta:</strong> {new Date(apt.startDateTime).toLocaleString('it-IT')}</p>
                  {apt.notes && <p><strong>Note:</strong> {apt.notes}</p>}
                </div>
                <div className="request-actions">
                  <button
                    onClick={() => updateAppointmentStatus(apt.id, 'Confirmed')}
                    className="btn-confirm"
                  >
                    Conferma
                  </button>
                  <button
                    onClick={() => updateAppointmentStatus(apt.id, 'Cancelled')}
                    className="btn-cancel"
                  >
                    Rifiuta
                  </button>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
};
