export const TYPES = { Apartment: 'Стан', House: 'Куќа', Studio: 'Гарсониера', Room: 'Соба' }
export const STATUSES = { Active: 'Достапен', Draft: 'Нацрт', Rented: 'Изнајмен', Archived: 'Архивиран' }
export const FLAGS = { isFurnished: 'Наместен', allowsPets: 'Миленици', allowsSmoking: 'Пушење' }
export const ROLES = { Owner: 'Сопственик', Tenant: 'Кирајџија' }
export const PAY_TYPES = { Rent: 'Кирија', Deposit: 'Депозит', PremiumListing: 'Премиум оглас' }
export const PAY_STATUS = { Pending: 'Во обработка', Completed: 'Завршено', Failed: 'Неуспешно', Refunded: 'Вратено' }

export const money = (n, currency = '€') => `${Number(n).toLocaleString('de-DE', { maximumFractionDigits: 2 })} ${currency}`
// сопствени имиња на месеци: не секој прелистувач има македонски формат
const MONTHS = ['јан', 'фев', 'мар', 'апр', 'мај', 'јун', 'јул', 'авг', 'сеп', 'окт', 'ное', 'дек']
const day = d => `${d.getDate()} ${MONTHS[d.getMonth()]}`
export const date = v => (v ? `${day(new Date(v))} ${new Date(v).getFullYear()}` : '')
export const dateTime = v => (v ? `${day(new Date(v))}, ${new Date(v).toTimeString().slice(0, 5)}` : '')
export const rooms = n => `${n} ${n % 10 === 1 && n % 100 !== 11 ? 'соба' : 'соби'}`
