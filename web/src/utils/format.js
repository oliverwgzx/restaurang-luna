const timeZone = 'Europe/Stockholm'

// Swedish locale formats dates as yyyy-mm-dd, the format date inputs use.
export const todayInStockholm = () => new Date().toLocaleDateString('sv-SE', { timeZone })

export const formatTime = (iso) =>
  new Date(iso).toLocaleTimeString('sv-SE', { timeZone, hour: '2-digit', minute: '2-digit' })

// Noon UTC stays on the same calendar day in Stockholm.
export const formatDate = (date) =>
  new Date(`${date}T12:00:00Z`).toLocaleDateString('sv-SE', {
    timeZone,
    weekday: 'long',
    day: 'numeric',
    month: 'long',
    year: 'numeric',
  })

export const formatGuests = (n) => `${n} ${n === 1 ? 'gäst' : 'gäster'}`

export const formatPrice = (price) => `${price.toLocaleString('sv-SE')} kr`
