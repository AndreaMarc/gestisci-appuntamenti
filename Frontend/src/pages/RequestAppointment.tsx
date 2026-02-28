import { useState, FormEvent } from 'react';
import './RequestAppointment.css';
import { config } from '../config';

interface TimeSlot {
  date: string;
  startTime: string;
  endTime: string;
  priority: number;
}

interface AppointmentRequest {
  fullName: string;
  email: string;
  phone: string;
  problemType: string;
  notes: string;
  timeSlots: TimeSlot[];
}

export const RequestAppointment = () => {
  const [formData, setFormData] = useState<AppointmentRequest>({
    fullName: '',
    email: '',
    phone: '',
    problemType: '',
    notes: '',
    timeSlots: [{ date: '', startTime: '', endTime: '', priority: 0 }]
  });

  const [loading, setLoading] = useState(false);
  const [success, setSuccess] = useState(false);
  const [error, setError] = useState('');
  const [confirmationCode, setConfirmationCode] = useState('');

  const handleAddTimeSlot = () => {
    setFormData({
      ...formData,
      timeSlots: [
        ...formData.timeSlots,
        { date: '', startTime: '', endTime: '', priority: formData.timeSlots.length }
      ]
    });
  };

  const handleRemoveTimeSlot = (index: number) => {
    if (formData.timeSlots.length > 1) {
      const newSlots = formData.timeSlots.filter((_, i) => i !== index);
      // Riordina le priorità
      newSlots.forEach((slot, i) => slot.priority = i);
      setFormData({ ...formData, timeSlots: newSlots });
    }
  };

  const handleTimeSlotChange = (index: number, field: keyof TimeSlot, value: string | number) => {
    const newSlots = [...formData.timeSlots];
    newSlots[index] = { ...newSlots[index], [field]: value };
    setFormData({ ...formData, timeSlots: newSlots });
  };

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError('');
    setSuccess(false);

    // Validazione
    if (formData.timeSlots.length === 0) {
      setError('Aggiungi almeno uno slot temporale disponibile');
      setLoading(false);
      return;
    }

    const invalidSlots = formData.timeSlots.filter(
      slot => !slot.date || !slot.startTime || !slot.endTime
    );

    if (invalidSlots.length > 0) {
      setError('Completa tutti gli slot temporali aggiunti');
      setLoading(false);
      return;
    }

    try {
      const response = await fetch(`${config.apiUrl}/api/public/appointments/request`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(formData),
      });

      const data = await response.json();

      if (data.success) {
        setSuccess(true);
        setConfirmationCode(data.confirmationCode || '');
        // Reset form
        setFormData({
          fullName: '',
          email: '',
          phone: '',
          problemType: '',
          notes: '',
          timeSlots: [{ date: '', startTime: '', endTime: '', priority: 0 }]
        });
      } else {
        setError(data.message || 'Errore durante la richiesta');
      }
    } catch (err) {
      setError('Errore di connessione. Riprova più tardi.');
    } finally {
      setLoading(false);
    }
  };

  const problemTypes = [
    'Consulenza generale',
    'Problema urgente',
    'Controllo periodico',
    'Prima visita',
    'Follow-up',
    'Altro'
  ];

  const getTodayDate = () => {
    const today = new Date();
    today.setDate(today.getDate());
    return today.toISOString().split('T')[0];
  };

  return (
    <div className="request-appointment-container">
      <div className="request-appointment-card">
        <h1>Richiedi un Appuntamento</h1>
        <p className="subtitle">Compila il form indicando la tua disponibilità e ti contatteremo per confermare</p>

        {success ? (
          <div className="success-message">
            <div className="success-icon">✓</div>
            <h2>Richiesta Inviata!</h2>
            <p>Ti contatteremo a breve per confermare l'appuntamento nella fascia oraria più comoda per entrambi.</p>
            <div className="confirmation-code">
              <strong>Codice conferma:</strong> {confirmationCode}
            </div>
            <button
              onClick={() => {
                setSuccess(false);
                setConfirmationCode('');
              }}
              className="btn-secondary"
            >
              Richiedi un altro appuntamento
            </button>
          </div>
        ) : (
          <form onSubmit={handleSubmit} className="appointment-form">
            {error && (
              <div className="error-message">
                {error}
              </div>
            )}

            <div className="form-section">
              <h3>Dati Personali</h3>

              <div className="form-group">
                <label htmlFor="fullName">Nome Completo *</label>
                <input
                  type="text"
                  id="fullName"
                  value={formData.fullName}
                  onChange={(e) => setFormData({ ...formData, fullName: e.target.value })}
                  required
                  placeholder="Mario Rossi"
                />
              </div>

              <div className="form-group">
                <label htmlFor="email">Email *</label>
                <input
                  type="email"
                  id="email"
                  value={formData.email}
                  onChange={(e) => setFormData({ ...formData, email: e.target.value })}
                  required
                  placeholder="mario.rossi@email.it"
                />
              </div>

              <div className="form-group">
                <label htmlFor="phone">Telefono *</label>
                <input
                  type="tel"
                  id="phone"
                  value={formData.phone}
                  onChange={(e) => setFormData({ ...formData, phone: e.target.value })}
                  required
                  placeholder="+39 333 1234567"
                />
              </div>

              <div className="form-group">
                <label htmlFor="problemType">Tipo di Problema *</label>
                <select
                  id="problemType"
                  value={formData.problemType}
                  onChange={(e) => setFormData({ ...formData, problemType: e.target.value })}
                  required
                >
                  <option value="">Seleziona...</option>
                  {problemTypes.map((type) => (
                    <option key={type} value={type}>
                      {type}
                    </option>
                  ))}
                </select>
              </div>
            </div>

            <div className="form-section">
              <div className="section-header">
                <h3>Disponibilità Orarie</h3>
                <p className="section-description">
                  Inserisci più fasce orarie in cui sei disponibile.
                  Ti contatteremo per confermare quella più comoda per entrambi.
                </p>
              </div>

              <div className="time-slots-container">
                {formData.timeSlots.map((slot, index) => (
                  <div key={index} className="time-slot-card">
                    <div className="slot-header">
                      <span className="slot-priority">Preferenza #{index + 1}</span>
                      {formData.timeSlots.length > 1 && (
                        <button
                          type="button"
                          onClick={() => handleRemoveTimeSlot(index)}
                          className="btn-remove-slot"
                          title="Rimuovi slot"
                        >
                          ✕
                        </button>
                      )}
                    </div>

                    <div className="slot-fields">
                      <div className="form-group">
                        <label>Data *</label>
                        <input
                          type="date"
                          value={slot.date}
                          onChange={(e) => handleTimeSlotChange(index, 'date', e.target.value)}
                          min={getTodayDate()}
                          required
                        />
                      </div>

                      <div className="form-group">
                        <label>Ora Inizio *</label>
                        <input
                          type="time"
                          value={slot.startTime}
                          onChange={(e) => handleTimeSlotChange(index, 'startTime', e.target.value)}
                          required
                        />
                      </div>

                      <div className="form-group">
                        <label>Ora Fine *</label>
                        <input
                          type="time"
                          value={slot.endTime}
                          onChange={(e) => handleTimeSlotChange(index, 'endTime', e.target.value)}
                          required
                        />
                      </div>
                    </div>
                  </div>
                ))}
              </div>

              <button
                type="button"
                onClick={handleAddTimeSlot}
                className="btn-add-slot"
              >
                + Aggiungi un'altra fascia oraria
              </button>
            </div>

            <div className="form-section">
              <div className="form-group">
                <label htmlFor="notes">Note aggiuntive</label>
                <textarea
                  id="notes"
                  value={formData.notes}
                  onChange={(e) => setFormData({ ...formData, notes: e.target.value })}
                  rows={4}
                  placeholder="Descrivi brevemente il motivo dell'appuntamento o altre informazioni utili..."
                />
              </div>
            </div>

            <button
              type="submit"
              className="btn-primary"
              disabled={loading}
            >
              {loading ? 'Invio in corso...' : 'Invia Richiesta'}
            </button>

            <p className="form-note">
              * Campi obbligatori
            </p>
          </form>
        )}
      </div>
    </div>
  );
};
