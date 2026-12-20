// Ile milisekund czekamy na odpowiedź serwera. Potem uznajemy, że nie odpowiada.
const TIMEOUT_MS = 10_000;

/**
 * Po co: odczytuje odpowiedź serwera albo zgłasza błąd z wyjaśnieniem dla człowieka.
 *
 * Gdzie i w jakim celu: klasa Session używa jej po każdym żądaniu, które może się nie udać.
 *
 * @param {Response} response Odpowiedź serwera.
 * @returns {Promise<object|null>} Dane z odpowiedzi albo null, gdy odpowiedź nie ma treści.
 */
async function read(response) {
    // Kod 204 znaczy „zrobione, nie mam nic do dodania”, więc nie ma czego czytać.
    if (response.status === 204) {
        // Null oznacza „brak danych”.
        return null;
    }

    // Każda inna odpowiedź jest zapisana w formacie JSON.
    const data = await response.json();

    // Kody od 200 do 299 oznaczają sukces.
    if (response.ok) {
        // Oddajemy dane.
        return data;
    }

    // Serwer wyjaśnia problem w polu detail, a błędy w poszczególnych polach formularza w polu errors.
    throw new Error(data.errors ? Object.values(data.errors).flat().join(' ') : data.detail);
}

/**
 * Po co: pilnuje JWT jednej roli i rozmawia z serwerem. To najważniejsza klasa na stronie.
 *
 * Gdzie i w jakim celu: app.js tworzy jeden egzemplarz i przez niego wysyła wszystkie żądania.
 * JWT trzymamy tylko w pamięci strony, więc po jej zamknięciu znika. Refresh tokena ta klasa w ogóle nie widzi:
 * leży w ciasteczku HttpOnly, które przeglądarka sama dołącza do żądań.
 */
export class Session {
    // Rola, dla której jest ta sesja: client, librarian albo admin. Znak # oznacza pole prywatne.
    #role;

    // Aktualny JWT. Pusty tekst oznacza, że nikt nie jest zalogowany.
    #token = '';

    // Funkcja, którą wołamy, gdy zmieni się JWT.
    #onToken;

    // Funkcja, którą wołamy, gdy zdarzy się coś wartego pokazania w dzienniku.
    #onEvent;

    /**
     * Po co: tworzy sesję dla jednej roli.
     *
     * Gdzie i w jakim celu: app.js robi to raz, zaraz po otwarciu strony.
     *
     * @param {string} role Rola: client, librarian albo admin.
     * @param {function(string, number): void} onToken Dostaje nowy JWT i liczbę sekund jego ważności.
     * @param {function(string): void} onEvent Dostaje opis zdarzenia.
     */
    constructor(role, onToken, onEvent) {
        // Zapamiętujemy rolę.
        this.#role = role;
        // Zapamiętujemy, kogo zawiadomić o nowym JWT.
        this.#onToken = onToken;
        // Zapamiętujemy, kogo zawiadomić o zdarzeniach.
        this.#onEvent = onEvent;
    }

    /**
     * Po co: loguje użytkownika.
     *
     * Gdzie i w jakim celu: woła ją formularz logowania. Każda rola ma własny adres (wymaganie 4.1).
     *
     * @param {string} login Login.
     * @param {string} password Hasło.
     */
    async login(login, password) {
        // Wysyłamy login i hasło pod adres tej roli.
        const response = await this.#send('POST', `/api/auth/${this.#role}/login`, { login, password });

        // Zapamiętujemy JWT z odpowiedzi. Refresh token przeglądarka schowała już w ciasteczku.
        this.#remember(await read(response));
    }

    /**
     * Po co: zakłada konto klienta i od razu go loguje.
     *
     * Gdzie i w jakim celu: woła ją formularz „Załóż konto” (wymaganie 3.13).
     *
     * @param {string} login Nowy login.
     * @param {string} password Nowe hasło.
     */
    async register(login, password) {
        // Zakładamy konto. Gdy się nie uda, funkcja read zgłosi błąd i dalej nie pójdziemy.
        await read(await this.#send('POST', '/api/auth/client/register', { login, password }));

        // Konto już jest, więc logujemy się tymi samymi danymi.
        await this.login(login, password);
    }

    /**
     * Po co: wymienia refresh token na nowy JWT.
     *
     * Gdzie i w jakim celu: app.js woła ją po otwarciu strony i gdy minie 15 sekund,
     * a metoda call wtedy, gdy serwer odrzuci stary JWT (wymaganie 4.4).
     *
     * @returns {Promise<boolean>} Prawda, gdy mamy nowy JWT.
     */
    async refresh() {
        // Zapamiętujemy, który JWT chcemy wymienić.
        const oldToken = this.#token;

        // Refresh token działa tylko raz. Zamek sprawia, że w jednej chwili wymienia go tylko jedna karta przeglądarki.
        return navigator.locks.request(`refresh-${this.#role}`, async () => {
            // Gdy czekaliśmy w kolejce, inne żądanie z tej strony mogło już przynieść nowy JWT.
            if (this.#token !== oldToken) {
                // Wtedy nie wymieniamy drugi raz. Pusty token oznacza, że w międzyczasie ktoś się wylogował.
                return this.#token !== '';
            }

            // Prosimy o wymianę. Ciasteczko z refresh tokenem dołączy przeglądarka.
            const response = await this.#send('POST', `/api/auth/${this.#role}/refresh`);

            // Serwer odmówił: refresh tokena brak albo stracił ważność.
            if (!response.ok) {
                // Wyjaśniamy to w dzienniku.
                this.#onEvent('Nie ma ważnego refresh tokena, więc trzeba podać hasło.');
                // Zapominamy stary JWT.
                this.#forget();
                // Nie mamy nowego JWT.
                return false;
            }

            // Wyjaśniamy w dzienniku, co się stało.
            this.#onEvent('Refresh token wymieniony na nowy JWT i nowy refresh token.');
            // Zapamiętujemy nowy JWT.
            this.#remember(await response.json());

            // Udało się.
            return true;
        });
    }

    /**
     * Po co: wylogowuje użytkownika.
     *
     * Gdzie i w jakim celu: woła ją przycisk „Wyloguj” oraz zmiana własnego hasła.
     */
    async logout() {
        // Część w nawiasie finally wykona się zawsze, nawet gdy serwer nie odpowie.
        try {
            // Serwer kończy sesję i każe przeglądarce wyrzucić ciasteczko.
            await this.#send('POST', `/api/auth/${this.#role}/logout`);
        } finally {
            // Zapominamy JWT.
            this.#forget();
        }
    }

    /**
     * Po co: wysyła żądanie z JWT, a gdy JWT jest nieważny, odświeża go i próbuje jeszcze raz.
     *
     * Gdzie i w jakim celu: app.js używa jej do wszystkiego oprócz logowania: do książek, klientów i kont.
     *
     * @param {string} method Metoda HTTP, na przykład GET.
     * @param {string} path Adres, na przykład /api/books.
     * @param {object} [body] Dane do wysłania.
     * @returns {Promise<object|null>} Dane z odpowiedzi.
     */
    async call(method, path, body) {
        // Pierwsza próba z JWT, który mamy.
        let response = await this.#send(method, path, body, this.#token);

        // Kod 401 znaczy, że serwer nie przyjął JWT, najczęściej dlatego, że minęło 15 sekund.
        if (response.status === 401) {
            // Wyjaśniamy to w dzienniku.
            this.#onEvent('Serwer nie przyjął JWT. Proszę o nowy i spróbuję jeszcze raz.');

            // Próbujemy dostać nowy JWT.
            if (!await this.refresh()) {
                // Nie udało się, więc trzeba podać hasło.
                throw new Error('Sesja się skończyła. Zaloguj się ponownie.');
            }

            // Druga próba, już z nowym JWT.
            response = await this.#send(method, path, body, this.#token);
        }

        // Odczytujemy odpowiedź albo zgłaszamy błąd.
        return read(response);
    }

    /**
     * Po co: wysyła jedno żądanie do serwera.
     *
     * Gdzie i w jakim celu: wspólny pomocnik wszystkich metod tej klasy.
     *
     * @param {string} method Metoda HTTP.
     * @param {string} path Adres.
     * @param {object} [body] Dane do wysłania.
     * @param {string} [token] JWT, jeśli adres go wymaga.
     * @returns {Promise<Response>} Odpowiedź serwera.
     */
    async #send(method, path, body, token) {
        // Nagłówki, czyli dodatkowe informacje o żądaniu.
        const headers = {};

        // Gdy wysyłamy dane, mówimy, że są w formacie JSON.
        if (body) {
            // Tego rodzaju treści spodziewa się serwer.
            headers['Content-Type'] = 'application/json';
        }

        // Gdy mamy JWT, pokazujemy go jak bilet przy wejściu.
        if (token) {
            // Słowo Bearer znaczy „okaziciel”: kto ma bilet, ten wchodzi.
            headers.Authorization = `Bearer ${token}`;
        }

        // Próbujemy się połączyć.
        try {
            // Wysyłamy żądanie i czekamy na odpowiedź, ale nie dłużej niż TIMEOUT_MS.
            const response = await fetch(path, {
                // Metoda i nagłówki.
                method, headers,
                // Dane w formacie JSON. Gdy ich nie ma, nic nie wysyłamy.
                body: JSON.stringify(body),
                // Po tym czasie przerywamy czekanie.
                signal: AbortSignal.timeout(TIMEOUT_MS)
            });

            // Zapisujemy w dzienniku, co wysłaliśmy i jaki był skutek.
            this.#onEvent(`${method} ${path} → ${response.status}`);

            // Oddajemy odpowiedź.
            return response;
        } catch (error) {
            // Nie było żadnej odpowiedzi, na przykład dlatego, że program jest wyłączony.
            throw new Error('Serwer nie odpowiada. Sprawdź, czy program działa.', { cause: error });
        }
    }

    /**
     * Po co: zapamiętuje nowy JWT i zawiadamia o nim stronę.
     *
     * Gdzie i w jakim celu: po zalogowaniu i po odświeżeniu.
     *
     * @param {{accessToken: string, expiresInSeconds: number}} answer Odpowiedź serwera.
     */
    #remember(answer) {
        // Nowy JWT zastępuje stary.
        this.#token = answer.accessToken;

        // Strona pokaże jego treść i zacznie odliczać czas.
        this.#onToken(answer.accessToken, answer.expiresInSeconds);
    }

    /**
     * Po co: zapomina JWT i zawiadamia o tym stronę.
     *
     * Gdzie i w jakim celu: po wylogowaniu i wtedy, gdy odświeżenie się nie udało.
     */
    #forget() {
        // Pusty tekst oznacza, że nikt nie jest zalogowany.
        this.#token = '';

        // Strona wyczyści dane i pokaże formularz logowania.
        this.#onToken('', 0);
    }
}
