// Alpine.js: mała biblioteka, która łączy dane z tego pliku z napisami x- w index.html. Leży na naszym serwerze.
import Alpine from '../lib/alpinejs-csp-3.17.6/module.esm.min.js';
// Odczytywanie napisów z JWT.
import { readClaims } from './jwt.js';
// Rozmowa z serwerem i pilnowanie tokenów.
import { Session } from './session.js';

// Trzy strony, po jednej dla każdej roli. Pole address to napis w adresie po „?rola=”.
const PAGES = [
    // Strona klienta.
    { role: 'client', address: 'klient', title: 'Klient', heading: 'Logowanie klienta' },
    // Strona bibliotekarza.
    { role: 'librarian', address: 'bibliotekarz', title: 'Bibliotekarz', heading: 'Logowanie bibliotekarza' },
    // Strona admina.
    { role: 'admin', address: 'admin', title: 'Admin', heading: 'Logowanie admina' }
];

// Znaczenie napisów z JWT. W tej kolejności pokazujemy je w tabelce.
const CLAIM_MEANINGS = {
    // Kim jesteś i co ci wolno.
    sub: 'numer konta',
    name: 'login',
    role: 'rola: od niej zależy, co wolno',
    status: 'status: od niego zależy limit książek',
    // Kiedy bilet powstał i jak długo działa.
    iat: 'kiedy bilet wydano',
    nbf: 'od kiedy działa',
    exp: 'do kiedy działa',
    // Kto go wydał i dla kogo.
    iss: 'kto wydał bilet',
    aud: 'dla kogo jest bilet',
    // Numery, które odróżniają ten bilet od innych.
    sid: 'numer sesji, czyli jednego zalogowania',
    jti: 'numer tego jednego biletu'
};

// Te napisy to czas zapisany jako liczba sekund od początku 1970 roku.
const TIME_CLAIMS = ['iat', 'nbf', 'exp'];

// Co ile milisekund sprawdzamy, czy JWT jeszcze działa.
const TICK_MS = 250;

// Ile ostatnich zdarzeń pamięta dziennik na stronie.
const MAX_EVENTS = 30;

// Sesja tworzona po otwarciu strony. Trzymamy ją poza danymi Alpine, żeby JWT nie trafił przypadkiem do HTML-a.
let session;

/**
 * Po co: zamienia wypełniony formularz na zwykły obiekt.
 *
 * Gdzie i w jakim celu: używają jej wszystkie metody obsługujące formularze.
 *
 * @param {HTMLFormElement} form Formularz ze strony.
 * @returns {object} Wartości pól, na przykład login i password.
 */
function readForm(form) {
    // Nazwy pól bierzemy z atrybutów name w index.html.
    return Object.fromEntries(new FormData(form));
}

/**
 * Po co: tworzy dane i zachowanie całej strony.
 *
 * Gdzie i w jakim celu: Alpine woła ją raz, bo w index.html jest napis x-data z nazwą library.
 * Gdy zmieni się któraś z poniższych wartości, Alpine sam poprawi stronę.
 *
 * @returns {object} Dane i metody, z których korzysta index.html.
 */
function createLibrary() {
    // Jeden duży obiekt: najpierw dane, a pod nimi metody.
    return {
        // Strona wybrana w adresie. Gdy w adresie nic nie ma, pokazujemy stronę klienta.
        page: PAGES.find(page => page.address === new URLSearchParams(location.search).get('rola')) ?? PAGES[0],
        // JWT podzielony na trzy części, żeby każda miała inny kolor.
        tokenParts: [],
        // Napisy z JWT albo null, gdy nikt nie jest zalogowany.
        claims: null,
        // Ile sekund w sumie działa JWT.
        lifetime: 0,
        // Ile sekund zostało.
        secondsLeft: 0,
        // O której godzinie JWT straci ważność (w milisekundach).
        expiresAt: 0,
        // Czy odświeżać JWT automatycznie. Można to wyłączyć, żeby zobaczyć, co się wtedy stanie.
        autoRefresh: true,
        // Czy odświeżanie właśnie trwa.
        renewing: false,
        // Czy listy z serwera są już pobrane.
        loaded: false,
        // Wiadomość dla użytkownika.
        message: '',
        // Czy wiadomość mówi o błędzie.
        failed: false,
        // Dziennik zdarzeń, najnowsze na górze.
        events: [],
        // Kolejny numer zdarzenia. Alpine potrzebuje go, żeby odróżniać wiersze.
        eventNumber: 0,
        // Książki z kolekcji (strona klienta i bibliotekarza).
        books: [],
        // Moje wypożyczenia (strona klienta).
        loans: [],
        // Ile książek naraz wolno mieć (strona klienta).
        limit: 0,
        // Klienci i ich książki (strona bibliotekarza).
        clients: [],
        // Wszystkie konta (strona admina).
        accounts: [],
        // Możliwe statusy klienta, od najniższego.
        statuses: ['bronze', 'silver', 'gold', 'platinum'],
        // Numer konta, przy którym kliknięto „Usuń” i czekamy na potwierdzenie.
        deletingId: null,

        /**
         * Po co: przygotowuje stronę do pracy.
         *
         * Gdzie i w jakim celu: Alpine woła ją sam, zaraz po otwarciu strony.
         */
        async init() {
            // Nazwa na karcie przeglądarki. Pomaga, gdy otwartych jest kilka kart z różnymi rolami.
            document.title = `Biblioteka: ${this.page.title}`;

            // Tworzymy sesję i mówimy, co zrobić z nowym JWT oraz ze zdarzeniem do dziennika.
            session = new Session(
                this.page.role,
                (token, seconds) => this.receive(token, seconds),
                text => this.log(text));

            // Cztery razy na sekundę sprawdzamy czas.
            setInterval(() => this.tick(), TICK_MS);

            // Jeśli w przeglądarce jest jeszcze ważny refresh token, wracamy do sesji bez pytania o hasło.
            await this.attempt(() => session.refresh());
        },

        /**
         * Po co: przyjmuje nowy JWT albo wiadomość, że JWT już nie ma.
         *
         * Gdzie i w jakim celu: woła ją klasa Session po zalogowaniu, odświeżeniu i wylogowaniu.
         *
         * @param {string} token Nowy JWT albo pusty tekst.
         * @param {number} seconds Ile sekund będzie ważny.
         */
        receive(token, seconds) {
            // Poprzednie napisy przydadzą się do porównania.
            const previous = this.claims;

            // Trzy części biletu do pokazania w kolorach.
            this.tokenParts = token.split('.');
            // Napisy z biletu albo null, gdy biletu nie ma.
            this.claims = token ? readClaims(token) : null;
            // Ile sekund w sumie działa ten bilet.
            this.lifetime = seconds;
            // Ile sekund zostało. Na początku wszystkie.
            this.secondsLeft = seconds;
            // Milisekund jest tysiąc razy więcej niż sekund.
            this.expiresAt = Date.now() + seconds * 1000;

            // Nikt nie jest zalogowany, więc czyścimy wszystkie dane, żeby nikt ich nie podejrzał.
            if (!this.claims) {
                // Ukrywamy części strony dla zalogowanych.
                this.loaded = false;
                // Zapominamy kolekcję książek.
                this.books = [];
                // Zapominamy wypożyczenia.
                this.loans = [];
                // Zapominamy klientów.
                this.clients = [];
                // Zapominamy konta.
                this.accounts = [];
            } else if (previous && previous.status !== this.claims.status) {
                // W nowym bilecie jest inny status niż w starym. To właśnie efekt działania admina (wymaganie 4.5).
                this.say(`Nowy JWT przyniósł zmianę statusu: ${previous.status} → ${this.claims.status}.`);
                // Zapisujemy to także w dzienniku.
                this.log(this.message);
            }
        },

        /**
         * Po co: odlicza czas do końca ważności JWT.
         *
         * Gdzie i w jakim celu: zegar ustawiony w metodzie init woła ją cztery razy na sekundę.
         */
        tick() {
            // Gdy nikt nie jest zalogowany, nie ma czego odliczać.
            if (!this.claims) {
                // Nie ma nic do zrobienia.
                return;
            }

            // Ile pełnych sekund zostało. Mniej niż zero być nie może.
            const left = Math.max(0, Math.ceil((this.expiresAt - Date.now()) / 1000));

            // Właśnie teraz JWT przestał działać.
            if (left === 0 && this.secondsLeft > 0) {
                // Zapisujemy to w dzienniku.
                this.log('JWT stracił ważność.');
            }

            // Pokazujemy nową liczbę sekund.
            this.secondsLeft = left;

            // Prosimy o nowy JWT, jeśli automatyczne odświeżanie jest włączone.
            if (left === 0 && this.autoRefresh) {
                // Resztą zajmie się metoda renew.
                this.renew();
            }
        },

        /**
         * Po co: odświeża JWT i listy na stronie.
         *
         * Gdzie i w jakim celu: woła ją metoda tick oraz przycisk „Odśwież teraz”.
         */
        async renew() {
            // Gdy odświeżanie już trwa, drugie nie jest potrzebne.
            if (this.renewing) {
                // Wystarczy to, które już trwa.
                return;
            }

            // Zaznaczamy, że zaczynamy.
            this.renewing = true;

            // Próbujemy odświeżyć. Jeśli się nie uda, trzeba będzie podać hasło.
            await this.attempt(async () => {
                // Metoda refresh odpowiada, czy mamy nowy JWT.
                if (!await session.refresh()) {
                    // Ten napis zobaczy użytkownik.
                    throw new Error('Sesja się skończyła. Zaloguj się ponownie.');
                }
            });

            // Zaznaczamy, że skończyliśmy.
            this.renewing = false;
        },

        /**
         * Po co: wykonuje jedną czynność, odświeża listy i mówi, jak poszło.
         *
         * Gdzie i w jakim celu: używają jej wszystkie przyciski i formularze, więc błędy obsługujemy w jednym miejscu.
         *
         * @param {function(): Promise<void>} action Czynność do wykonania.
         * @param {string} [success] Wiadomość po udanej czynności.
         * @returns {Promise<boolean>} Prawda, gdy się udało.
         */
        async attempt(action, success) {
            // Część w nawiasie catch wykona się tylko wtedy, gdy coś pójdzie źle.
            try {
                // Robimy to, o co poproszono.
                await action();

                // Pobieramy świeże listy, żeby było widać zmianę.
                await this.load();

                // Chwalimy się sukcesem, jeśli jest czym.
                if (success) {
                    // Pokazujemy wiadomość na górze strony.
                    this.say(success);
                }

                // Udało się.
                return true;
            } catch (error) {
                // Pokazujemy wyjaśnienie błędu.
                this.say(error.message, true);

                // Nie udało się.
                return false;
            }
        },

        /**
         * Po co: wysyła dane z formularza i czyści go, gdy wszystko się udało.
         *
         * Gdzie i w jakim celu: używają jej wszystkie formularze. Po błędzie dane zostają, żeby można je było poprawić.
         *
         * @param {HTMLFormElement} form Formularz ze strony.
         * @param {function(object): Promise<void>} action Czynność, która dostaje wartości pól.
         * @param {string} success Wiadomość po udanej czynności.
         */
        async submit(form, action, success) {
            // Wykonujemy czynność, podając jej wartości pól.
            if (await this.attempt(() => action(readForm(form)), success)) {
                // Czyścimy pola, także te z hasłem.
                form.reset();
            }
        },

        /**
         * Po co: pobiera z serwera listy potrzebne na tej stronie.
         *
         * Gdzie i w jakim celu: po zalogowaniu, po każdej zmianie i po każdym odświeżeniu JWT.
         */
        async load() {
            // Bez JWT serwer i tak nic nie pokaże.
            if (!this.claims) {
                // Nie ma po co pytać.
                return;
            }

            // Admin ogląda listę kont.
            if (this.page.role === 'admin') {
                // Pobieramy konta.
                this.accounts = await session.call('GET', '/api/admin/accounts');
            } else {
                // Klient i bibliotekarz oglądają całą kolekcję książek.
                const books = await session.call('GET', '/api/books');
                // Układamy ją według polskiego alfabetu.
                this.books = books.toSorted((a, b) => a.title.localeCompare(b.title, 'pl'));
            }

            // Bibliotekarz ogląda klientów razem z ich książkami.
            if (this.page.role === 'librarian') {
                // Pobieramy klientów.
                this.clients = await session.call('GET', '/api/clients');
            }

            // Klient ogląda swoje wypożyczenia i limit, który wynika ze statusu w JWT.
            if (this.page.role === 'client') {
                // Jedno i drugie przychodzi w tej samej odpowiedzi.
                const { items, limit } = await session.call('GET', '/api/loans');
                // Książki, które klient ma u siebie.
                this.loans = items;
                // Ile książek wolno mu mieć.
                this.limit = limit;
            }

            // Wszystko już jest, więc można pokazać stronę. Wcześniej migałyby na niej puste listy.
            this.loaded = true;
        },

        /**
         * Po co: mówi, czy pokazać część strony przeznaczoną dla podanej roli.
         *
         * Gdzie i w jakim celu: warunki x-if w index.html. To tylko wygoda, a nie ochrona. Uprawnień pilnuje serwer.
         *
         * @param {string} role Rola: client, librarian albo admin.
         * @returns {boolean} Prawda, gdy to strona tej roli i listy są już pobrane.
         */
        shows(role) {
            // Muszą być spełnione oba warunki.
            return this.loaded && this.page.role === role;
        },

        /**
         * Po co: podaje polską nazwę roli.
         *
         * Gdzie i w jakim celu: tabelka kont na stronie admina.
         *
         * @param {string} role Rola po angielsku, tak jak w API.
         * @returns {string} Nazwa po polsku.
         */
        roleName(role) {
            // Szukamy strony tej roli i bierzemy z niej polską nazwę.
            return PAGES.find(page => page.role === role).address;
        },

        /**
         * Po co: loguje użytkownika.
         *
         * Gdzie i w jakim celu: formularz logowania.
         *
         * @param {HTMLFormElement} form Formularz ze strony.
         */
        logIn(form) {
            // Login i hasło z formularza przekazujemy sesji.
            return this.submit(form, ({ login, password }) => session.login(login, password), 'Zalogowano.');
        },

        /**
         * Po co: zakłada konto klienta i loguje go.
         *
         * Gdzie i w jakim celu: formularz „Załóż konto” na stronie klienta.
         *
         * @param {HTMLFormElement} form Formularz ze strony.
         */
        register(form) {
            // Sesja zakłada konto i od razu loguje.
            return this.submit(form, ({ login, password }) => session.register(login, password), 'Konto założone. Zalogowano.');
        },

        /**
         * Po co: wylogowuje użytkownika.
         *
         * Gdzie i w jakim celu: przycisk „Wyloguj”.
         */
        logOut() {
            // Sesja zawiadamia serwer i zapomina JWT.
            return this.attempt(() => session.logout(), 'Wylogowano. Ani JWT, ani refresh token już nie działają.');
        },

        /**
         * Po co: zmienia hasło zalogowanemu użytkownikowi.
         *
         * Gdzie i w jakim celu: formularz „Moje hasło” (wymaganie 3.9).
         *
         * @param {HTMLFormElement} form Formularz ze strony.
         */
        changeOwnPassword(form) {
            // Robimy dwie rzeczy, jedną po drugiej.
            return this.submit(form, async passwords => {
                // Wysyłamy stare i nowe hasło.
                await session.call('PUT', '/api/account/password', passwords);
                // Serwer zakończył wszystkie sesje tego konta, więc wylogowujemy się też na stronie.
                await session.logout();
            }, 'Hasło zmienione. Zaloguj się nowym hasłem.');
        },

        /**
         * Po co: wypożycza książkę.
         *
         * Gdzie i w jakim celu: przycisk „Wypożycz” na stronie klienta (wymaganie 3.15).
         *
         * @param {{id: number, title: string}} book Wybrana książka.
         */
        borrow(book) {
            // Wysyłamy serwerowi numer książki.
            return this.attempt(() => session.call('POST', '/api/loans', { bookId: book.id }), `Wypożyczono: ${book.title}.`);
        },

        /**
         * Po co: oddaje książkę.
         *
         * Gdzie i w jakim celu: przycisk „Oddaj” na stronie klienta (wymaganie 3.15).
         *
         * @param {{id: number, title: string}} loan Wybrane wypożyczenie.
         */
        giveBack(loan) {
            // Wysyłamy serwerowi numer wypożyczenia.
            return this.attempt(() => session.call('DELETE', `/api/loans/${loan.id}`), `Oddano: ${loan.title}.`);
        },

        /**
         * Po co: mówi, czy klient ma już tę książkę.
         *
         * Gdzie i w jakim celu: przy takiej książce zamiast przycisku jest napis „masz ją”.
         *
         * @param {number} bookId Numer książki.
         * @returns {boolean} Prawda, gdy książka jest wypożyczona.
         */
        hasBook(bookId) {
            // Szukamy tej książki wśród wypożyczonych.
            return this.loans.some(loan => loan.bookId === bookId);
        },

        /**
         * Po co: dodaje książkę do kolekcji.
         *
         * Gdzie i w jakim celu: formularz „Dodaj książkę” na stronie bibliotekarza (wymaganie 3.12).
         *
         * @param {HTMLFormElement} form Formularz ze strony.
         */
        addBook(form) {
            // Wysyłamy serwerowi tytuł i autora.
            return this.submit(form, book => session.call('POST', '/api/books', book), 'Książka dodana.');
        },

        /**
         * Po co: zmienia status klienta.
         *
         * Gdzie i w jakim celu: lista statusów na stronie admina i bibliotekarza (wymagania 3.7 i 3.11).
         *
         * @param {{id: number, login: string}} client Konto klienta.
         * @param {string} status Nowy status.
         */
        changeStatus(client, status) {
            // Wysyłamy serwerowi nowy status.
            return this.attempt(
                () => session.call('PUT', `/api/clients/${client.id}/status`, { status }),
                `${client.login}: nowy status to ${status}. Klient zobaczy go, gdy odświeży się jego JWT.`);
        },

        /**
         * Po co: dodaje admina albo bibliotekarza.
         *
         * Gdzie i w jakim celu: formularz „Dodaj pracownika” na stronie admina (wymagania 3.4 i 3.5).
         *
         * @param {HTMLFormElement} form Formularz ze strony.
         */
        addStaff(form) {
            // Rola wybrana w formularzu jest końcówką adresu.
            return this.submit(
                form,
                ({ kind, login, password }) => session.call('POST', `/api/admin/${kind}`, { login, password }),
                'Konto pracownika dodane.');
        },

        /**
         * Po co: kasuje konto admina albo bibliotekarza, ale dopiero po drugim kliknięciu.
         *
         * Gdzie i w jakim celu: przycisk „Usuń” na stronie admina (wymagania 3.4 i 3.5).
         *
         * @param {{id: number, login: string}} account Konto do skasowania.
         */
        async deleteAccount(account) {
            // Pierwsze kliknięcie tylko zmienia napis na przycisku w pytanie.
            if (this.deletingId !== account.id) {
                // Zapamiętujemy, o które konto pytamy.
                this.deletingId = account.id;
                // Czekamy na drugie kliknięcie.
                return;
            }

            // Drugie kliknięcie oznacza „tak”. Zapominamy o pytaniu.
            this.deletingId = null;

            // Kasujemy konto.
            await this.attempt(() => session.call('DELETE', `/api/admin/accounts/${account.id}`), `Konto ${account.login} usunięte.`);
        },

        /**
         * Po co: ustawia nowe hasło innemu użytkownikowi.
         *
         * Gdzie i w jakim celu: formularz „Ustaw komuś nowe hasło” na stronie admina (wymagania 3.4 i 3.6).
         *
         * @param {HTMLFormElement} form Formularz ze strony.
         */
        setPassword(form) {
            // Wysyłamy nowe hasło pod adres wybranego konta.
            return this.submit(
                form,
                ({ id, password }) => session.call('PUT', `/api/admin/accounts/${id}/password`, { password }),
                'Hasło zmienione. Ten użytkownik musi zalogować się od nowa.');
        },

        /**
         * Po co: podaje wszystkie konta oprócz własnego.
         *
         * Gdzie i w jakim celu: lista w formularzu „Ustaw komuś nowe hasło”. Własne hasło zmienia się w „Moje hasło”.
         *
         * @returns {object[]} Lista kont.
         */
        otherAccounts() {
            // Własne konto poznajemy po loginie z JWT.
            return this.accounts.filter(account => account.login !== this.claims.name);
        },

        /**
         * Po co: tworzy napis do lewego górnego rogu.
         *
         * Gdzie i w jakim celu: klient widzi tam swój status (wymaganie 6.2), a admin i bibliotekarz swoją rolę.
         *
         * @returns {string} Gotowy napis.
         */
        badge() {
            // Nikt nie jest zalogowany.
            if (!this.claims) {
                // Mówimy to wprost.
                return 'Nie zalogowano';
            }

            // Status bierzemy z JWT, a nie z bazy. Dlatego zmienia się dopiero razem z biletem.
            return this.claims.status ? `Status: ${this.claims.status}` : this.page.title;
        },

        /**
         * Po co: przygotowuje wiersze tabelki z napisami z JWT.
         *
         * Gdzie i w jakim celu: panel „Twój JWT”.
         *
         * @returns {{name: string, value: string, meaning: string}[]} Wiersze tabelki.
         */
        claimRows() {
            // Bierzemy napisy w ustalonej kolejności, ale tylko te, które są w tym bilecie.
            return Object.entries(CLAIM_MEANINGS).filter(([name]) => name in this.claims).map(([name, meaning]) => ({
                // Nazwa napisu, na przykład exp.
                name,
                // Czas zamieniamy na zwykłą godzinę, a resztę pokazujemy bez zmian.
                value: TIME_CLAIMS.includes(name) ? new Date(this.claims[name] * 1000).toLocaleTimeString('pl') : this.claims[name],
                // Wyjaśnienie po polsku.
                meaning
            }));
        },

        /**
         * Po co: pokazuje wiadomość na górze strony.
         *
         * Gdzie i w jakim celu: po każdej czynności użytkownik ma wiedzieć, jak poszło.
         *
         * @param {string} text Treść wiadomości.
         * @param {boolean} [failed] Czy to wiadomość o błędzie.
         */
        say(text, failed = false) {
            // Treść.
            this.message = text;
            // Od tego zależy kolor.
            this.failed = failed;
        },

        /**
         * Po co: dopisuje zdarzenie do dziennika na stronie.
         *
         * Gdzie i w jakim celu: dzięki dziennikowi widać, kiedy strona wysyła żądania i odświeża JWT.
         *
         * @param {string} text Opis zdarzenia.
         */
        log(text) {
            // Nowy numer dla nowego zdarzenia.
            this.eventNumber += 1;
            // Nowe zdarzenie trafia na początek, a najstarsze znikają.
            this.events = [
                // Nowe zdarzenie.
                { number: this.eventNumber, time: new Date().toLocaleTimeString('pl'), text },
                // Dotychczasowe zdarzenia.
                ...this.events
            ].slice(0, MAX_EVENTS);
        }
    };
}

// Mówimy bibliotece Alpine, że nazwa library w index.html oznacza dane i metody z tego pliku.
Alpine.data('library', createLibrary);

// Uruchamiamy Alpine. Od tej chwili strona żyje.
Alpine.start();
