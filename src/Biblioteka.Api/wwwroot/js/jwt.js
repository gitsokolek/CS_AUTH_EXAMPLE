/**
 * Po co: odczytuje napisy (fachowo „claims”) zapisane w JWT.
 *
 * Gdzie i w jakim celu: app.js pokazuje te napisy na stronie, żeby było widać, co jest w środku biletu.
 * Uwaga: to nie jest sprawdzanie biletu. Podpis sprawdza tylko serwer, bo tylko on zna tajny klucz.
 *
 * @param {string} token JWT otrzymany z serwera.
 * @returns {object} Napisy z biletu, na przykład sub, role i exp.
 */
export function readClaims(token) {
    // JWT ma trzy części rozdzielone kropkami: nagłówek, napisy i podpis. Bierzemy środkową.
    const [, payload] = token.split('.');

    // Ta część jest zapisana w base64url, czyli bajty udają zwykłe litery i cyfry. Zamieniamy je z powrotem na bajty.
    const bytes = Uint8Array.fromBase64(payload, { alphabet: 'base64url' });

    // Bajty zamieniamy na tekst, a tekst w formacie JSON na obiekt, z którego łatwo czytać.
    return JSON.parse(new TextDecoder().decode(bytes));
}
