"use strict";
function formattingDateTime(date, locale = 'en-IN') {
    return Intl.DateTimeFormat(locale, {
        weekday: 'long',
        day: '2-digit',
        month: 'long',
        year: 'numeric',
        hour: '2-digit',
        minute: '2-digit'
    }).format(date);
}
console.log(formattingDateTime(new Date(), 'kn-IN')); // Kannada
console.log(formattingDateTime(new Date(), 'mr-IN')); // Marathi
console.log(formattingDateTime(new Date(), 'hi-IN')); // Hindi
console.log(formattingDateTime(new Date(), 'en-IN')); // English (India)
console.log(formattingDateTime(new Date(), 'ta-IN')); // Tamil
console.log(formattingDateTime(new Date(), 'te-IN')); // Telugu
console.log(formattingDateTime(new Date(), 'ml-IN')); // Malayalam
console.log(formattingDateTime(new Date(), 'gu-IN')); // Gujarati
console.log(formattingDateTime(new Date(), 'bn-IN')); // Bengali
console.log(formattingDateTime(new Date(), 'pa-IN')); // Punjabi
console.log(formattingDateTime(new Date(), 'ur-IN')); // Urdu
console.log(formattingDateTime(new Date(), 'or-IN')); // Odia
console.log(formattingDateTime(new Date(), 'en-US')); // American English
console.log(formattingDateTime(new Date(), 'en-GB')); // British English
console.log(formattingDateTime(new Date(), 'fr-FR')); // French
console.log(formattingDateTime(new Date(), 'de-DE')); // German
console.log(formattingDateTime(new Date(), 'ja-JP')); // Japanese
console.log(formattingDateTime(new Date(), 'zh-CN')); // Chinese
console.log(formattingDateTime(new Date(), 'ko-KR')); // Korean
console.log(formattingDateTime(new Date(), 'ru-RU')); // Russian
console.log(formattingDateTime(new Date(), 'ar-SA')); // Arabic
console.log(formattingDateTime(new Date(), 'it-IT')); // Italian
console.log(formattingDateTime(new Date(), 'es-ES')); // Spanish
function currencyFormat(value, locale = 'en-IN', symbol = 'INR') {
    return Intl.NumberFormat(locale, {
        currency: symbol,
        style: 'currency',
        maximumFractionDigits: 2,
        minimumFractionDigits: 2,
    }).format(value);
}
console.log();
console.log(currencyFormat(1200, 'en-ES', 'USD'));
//# sourceMappingURL=intl-date-time-formatting.js.map