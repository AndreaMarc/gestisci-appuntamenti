// Configurazione API
const isDevelopment = window.location.hostname === 'localhost' ||
                       window.location.hostname === '127.0.0.1';

export const config = {
  // URL del backend - modifica questo con l'URL del tuo server di produzione
  apiUrl: isDevelopment
    ? 'http://localhost:5003'
    : 'https://tuodominio.com', // IMPORTANTE: Sostituisci con il tuo dominio

  // Altre configurazioni
  appName: 'Gestione Appuntamenti',
  appVersion: '1.0.0'
};
