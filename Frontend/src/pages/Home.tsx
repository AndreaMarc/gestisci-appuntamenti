import { useState, useEffect } from 'react';
import { Calendar, momentLocalizer, View } from 'react-big-calendar';
import moment from 'moment';
import 'moment/locale/it';
import 'react-big-calendar/lib/css/react-big-calendar.css';
import './Home.css';
import { config } from '../config';

moment.locale('it');
const localizer = momentLocalizer(moment);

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

interface CalendarEvent {
  id: number;
  title: string;
  start: Date;
  end: Date;
  resource: Appointment;
}

export const Home = () => {
  const [appointments, setAppointments] = useState<Appointment[]>([]);
  const [filteredAppointments, setFilteredAppointments] = useState<Appointment[]>([]);
  const [statusFilter, setStatusFilter] = useState<'all' | 'confirmed' | 'pending'>('confirmed');
  const [loading, setLoading] = useState(true);
  const [currentView, setCurrentView] = useState<View>('month');
  const [currentDate, setCurrentDate] = useState(new Date());

  useEffect(() => {
    fetchAppointments();
  }, []);

  useEffect(() => {
    if (statusFilter === 'all') {
      setFilteredAppointments(appointments);
    } else if (statusFilter === 'confirmed') {
      setFilteredAppointments(appointments.filter(a => a.status === 'Confirmed' || a.status === 'Scheduled'));
    } else if (statusFilter === 'pending') {
      setFilteredAppointments(appointments.filter(a => a.status === 'Pending'));
    }
  }, [statusFilter, appointments]);

  const fetchAppointments = async () => {
    try {
      const response = await fetch(`${config.apiUrl}/api/appointments`);
      const data = await response.json();
      setAppointments(data);
      setFilteredAppointments(data.filter((a: Appointment) => a.status === 'Confirmed' || a.status === 'Scheduled'));
    } catch (error) {
      console.error('Errore:', error);
    } finally {
      setLoading(false);
    }
  };

  const events: CalendarEvent[] = filteredAppointments.map(apt => ({
    id: apt.id,
    title: `${apt.clientName} - ${apt.serviceName}`,
    start: new Date(apt.startDateTime),
    end: new Date(apt.endDateTime),
    resource: apt
  }));

  const getEventStyle = (event: CalendarEvent) => {
    const status = event.resource.status;
    let backgroundColor = '#3174ad';

    switch (status) {
      case 'Confirmed':
      case 'Scheduled':
        backgroundColor = '#28a745';
        break;
      case 'Pending':
        backgroundColor = '#ffc107';
        break;
      case 'Completed':
        backgroundColor = '#6c757d';
        break;
      case 'Cancelled':
        backgroundColor = '#dc3545';
        break;
    }

    return {
      style: {
        backgroundColor,
        borderRadius: '5px',
        opacity: 0.9,
        color: 'white',
        border: '0px',
        display: 'block'
      }
    };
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

  const handleSelectEvent = (event: CalendarEvent) => {
    const apt = event.resource;
    alert(`
Appuntamento: ${apt.title}
Cliente: ${apt.clientName}
Servizio: ${apt.serviceName}
Problema: ${apt.problemType}
Data: ${moment(apt.startDateTime).format('DD/MM/YYYY HH:mm')}
Stato: ${getStatusLabel(apt.status)}
Prezzo: €${apt.servicePrice.toFixed(2)}
    `);
  };

  if (loading) return <div className="loading">Caricamento...</div>;

  return (
    <div className="home-container">
      <div className="home-header">
        <h1>Calendario Appuntamenti</h1>
        <div className="calendar-filters">
          <label>Visualizza:</label>
          <select
            value={statusFilter}
            onChange={(e) => setStatusFilter(e.target.value as 'all' | 'confirmed' | 'pending')}
            className="filter-select"
          >
            <option value="confirmed">Solo Confermati</option>
            <option value="pending">In Attesa di Conferma</option>
            <option value="all">Tutti gli Appuntamenti</option>
          </select>
        </div>
      </div>

      <div className="calendar-stats">
        <div className="stat-badge confirmed">
          <span className="stat-number">{appointments.filter(a => a.status === 'Confirmed' || a.status === 'Scheduled').length}</span>
          <span className="stat-label">Confermati</span>
        </div>
        <div className="stat-badge pending">
          <span className="stat-number">{appointments.filter(a => a.status === 'Pending').length}</span>
          <span className="stat-label">In Attesa</span>
        </div>
        <div className="stat-badge total">
          <span className="stat-number">{appointments.length}</span>
          <span className="stat-label">Totali</span>
        </div>
      </div>

      <div className="calendar-wrapper">
        <Calendar
          localizer={localizer}
          events={events}
          startAccessor="start"
          endAccessor="end"
          style={{ height: 600 }}
          onSelectEvent={handleSelectEvent}
          eventPropGetter={getEventStyle}
          view={currentView}
          onView={setCurrentView}
          date={currentDate}
          onNavigate={setCurrentDate}
          messages={{
            next: 'Prossimo',
            previous: 'Precedente',
            today: 'Oggi',
            month: 'Mese',
            week: 'Settimana',
            day: 'Giorno',
            agenda: 'Agenda',
            date: 'Data',
            time: 'Ora',
            event: 'Evento',
            noEventsInRange: 'Nessun appuntamento in questo periodo',
            showMore: (total) => `+ ${total} altri`
          }}
        />
      </div>

      <div className="calendar-legend">
        <h3>Legenda</h3>
        <div className="legend-items">
          <div className="legend-item">
            <span className="legend-color confirmed"></span>
            <span>Confermato/Programmato</span>
          </div>
          <div className="legend-item">
            <span className="legend-color pending"></span>
            <span>In Attesa</span>
          </div>
          <div className="legend-item">
            <span className="legend-color completed"></span>
            <span>Completato</span>
          </div>
          <div className="legend-item">
            <span className="legend-color cancelled"></span>
            <span>Cancellato</span>
          </div>
        </div>
      </div>
    </div>
  );
};
