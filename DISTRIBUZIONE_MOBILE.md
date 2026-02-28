# Guida alla Distribuzione Mobile

## 📱 Applicazione Mobile con Capacitor

L'applicazione è stata configurata con Capacitor per essere distribuita su Android e iOS.

## ✅ Stato Attuale

- ✅ Capacitor installato e configurato
- ✅ Build di produzione creata
- ✅ Piattaforma Android aggiunta
- ⏳ Piattaforma iOS (richiede macOS)

## 🤖 Distribuzione Android

### Prerequisiti
1. **Android Studio** installato
2. **JDK 17** o superiore
3. **Android SDK** (installato tramite Android Studio)

### Passi per creare l'APK

1. **Apri il progetto Android in Android Studio:**
   ```bash
   cd Frontend
   yarn cap open android
   ```

2. **Configura la firma dell'app:**
   - In Android Studio, vai su `Build > Generate Signed Bundle / APK`
   - Seleziona `APK`
   - Crea un nuovo keystore oppure usa uno esistente
   - **IMPORTANTE**: Salva le credenziali del keystore in un posto sicuro!

3. **Build l'APK:**
   - Build > Build Bundle(s) / APK(s) > Build APK(s)
   - Oppure da terminale:
   ```bash
   cd Frontend/android
   ./gradlew assembleRelease
   ```

4. **L'APK si troverà in:**
   ```
   Frontend/android/app/build/outputs/apk/release/app-release.apk
   ```

### Distribuzione su Google Play Store

1. Crea un account sviluppatore Google Play (costo una tantum di $25)
2. Crea una nuova app nella Console di Google Play
3. Compila tutte le informazioni richieste:
   - Descrizione dell'app
   - Screenshot (almeno 2 per ogni tipo di dispositivo)
   - Icona dell'app (512x512 px)
   - Grafica promozionale
4. Carica l'APK firmato
5. Imposta il pricing (gratuita/a pagamento)
6. Pubblica l'app

## 🍎 Distribuzione iOS

### Prerequisiti
1. **macOS** con Xcode installato
2. **Account Apple Developer** ($99/anno)
3. **Certificati e profili di provisioning**

### Passi per creare l'app iOS

1. **Aggiungi la piattaforma iOS:**
   ```bash
   cd Frontend
   yarn cap add ios
   ```

2. **Apri il progetto in Xcode:**
   ```bash
   yarn cap open ios
   ```

3. **Configura il bundle identifier:**
   - In Xcode, seleziona il progetto
   - In "Signing & Capabilities", imposta il tuo team
   - Verifica che il Bundle Identifier sia: `com.gestisciappuntamenti.app`

4. **Build per distribuzione:**
   - Product > Archive
   - Organizer > Distribute App
   - Scegli "App Store Connect"
   - Segui la procedura guidata

### Distribuzione su App Store

1. Accedi ad App Store Connect
2. Crea una nuova app
3. Compila tutte le informazioni richieste
4. Carica la build tramite Xcode
5. Sottoponi l'app per la revisione Apple
6. Attendi l'approvazione (solitamente 24-48 ore)

## 🔧 Configurazione Backend

### IMPORTANTE: Configura l'URL del Backend

1. Apri `Frontend/src/config.ts`
2. Sostituisci `'https://tuodominio.com'` con l'URL effettivo del tuo server backend
3. Rigenera la build:
   ```bash
   cd Frontend
   yarn build
   yarn cap sync
   ```

### Opzioni per il Backend

1. **Deploy su VPS/Server dedicato:**
   - Configura HTTPS con certificato SSL
   - Usa un reverse proxy (Nginx/Apache)
   - Esempio URL: `https://api.gestisciappuntamenti.com`

2. **Deploy su servizi cloud:**
   - Azure App Service
   - AWS Elastic Beanstalk
   - Google Cloud Run
   - DigitalOcean App Platform

3. **Database MySQL OVH:**
   - Già configurato e funzionante
   - Assicurati che il server accetti connessioni dall'IP del server di produzione

## 📝 Comandi Utili

```bash
# Build web app
cd Frontend
yarn build

# Sincronizza con le piattaforme native
yarn cap sync

# Aprire in Android Studio
yarn cap open android

# Aprire in Xcode (solo macOS)
yarn cap open ios

# Aggiornare dopo modifiche al codice
yarn build && yarn cap sync

# Live reload durante sviluppo
yarn cap run android -l
yarn cap run ios -l
```

## 🎨 Personalizzazione

### Icona dell'app
1. Crea un'icona 1024x1024 px
2. Usa un generatore di icone come https://icon.kitchen
3. Sostituisci i file in:
   - `Frontend/android/app/src/main/res/mipmap-*/ic_launcher.png`
   - `Frontend/ios/App/App/Assets.xcassets/AppIcon.appiconset/`

### Splash Screen
1. Crea un'immagine 2732x2732 px
2. Sostituisci in:
   - `Frontend/android/app/src/main/res/drawable*/splash.png`
   - `Frontend/ios/App/App/Assets.xcassets/Splash.imageset/`

## 🔐 Sicurezza

1. **HTTPS obbligatorio per produzione**
2. **Usa variabili d'ambiente per chiavi sensibili**
3. **Implementa autenticazione JWT** per le API protette
4. **Abilita rate limiting** sul backend
5. **Valida tutti gli input** lato server

## 📊 Monitoraggio

Considera l'integrazione di:
- **Firebase Analytics** per tracciare l'uso dell'app
- **Crashlytics** per monitorare crash
- **Sentry** per error tracking

## 🚀 Aggiornamenti

Per pubblicare aggiornamenti:
1. Modifica il codice
2. Incrementa la versione in `Frontend/package.json`
3. Incrementa `versionCode` (Android) e `CFBundleVersion` (iOS)
4. Build e sincronizza:
   ```bash
   yarn build && yarn cap sync
   ```
5. Genera nuovi APK/IPA
6. Pubblica sugli store

## 📞 Supporto

Per problemi con Capacitor, consulta:
- Documentazione ufficiale: https://capacitorjs.com/docs
- Community forum: https://forum.ionicframework.com/
